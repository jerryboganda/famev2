using FAME.Infrastructure.Persistence;
using FAME.Modules.Assessment.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Assessment.Features.Questions;

// ── List Questions ──────────────────────────────────────────────

public sealed record ListQuestionsQuery(
    Guid? QuestionBankId = null,
    string? Subject = null,
    string? Topic = null,
    string? Difficulty = null,
    bool? IsApproved = null,
    string? Search = null,
    Guid? After = null,
    int PageSize = 20) : IRequest<PagedList<QuestionListDto>>;

internal sealed class ListQuestionsHandler(ApplicationDbContext db)
    : IRequestHandler<ListQuestionsQuery, PagedList<QuestionListDto>>
{
    public async Task<PagedList<QuestionListDto>> Handle(
        ListQuestionsQuery request, CancellationToken cancellationToken)
    {
        var query = db.Set<Question>().AsNoTracking().Where(q => q.IsActive);

        if (request.QuestionBankId.HasValue)
            query = query.Where(q => q.QuestionBankId == request.QuestionBankId.Value);

        if (!string.IsNullOrWhiteSpace(request.Subject))
            query = query.Where(q => q.Subject == request.Subject);

        if (!string.IsNullOrWhiteSpace(request.Topic))
            query = query.Where(q => q.Topic == request.Topic);

        if (!string.IsNullOrWhiteSpace(request.Difficulty) &&
            Enum.TryParse<DifficultyLevel>(request.Difficulty, true, out var diff))
            query = query.Where(q => q.Difficulty == diff);

        if (request.IsApproved.HasValue)
            query = query.Where(q => q.IsApproved == request.IsApproved.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(q => EF.Functions.ILike(q.Stem, $"%{request.Search}%"));

        var totalCount = await query.CountAsync(cancellationToken);

        if (request.After.HasValue)
            query = query.Where(q => q.Id.CompareTo(request.After.Value) > 0);

        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var items = await query
            .OrderBy(q => q.Id)
            .Take(pageSize + 1)
            .Select(q => new QuestionListDto(
                q.Id,
                q.Stem,
                q.Difficulty.ToString(),
                q.Subject,
                q.Topic,
                q.Year,
                q.IsApproved,
                q.IsActive,
                q.Options.Count))
            .ToListAsync(cancellationToken);

        Guid? nextCursor = items.Count > pageSize ? items[pageSize].Id : null;
        if (items.Count > pageSize)
            items.RemoveAt(pageSize);

        return PagedList<QuestionListDto>.Create(items, totalCount, pageSize, nextCursor);
    }
}

// ── Get Question By Id ──────────────────────────────────────────

public sealed record GetQuestionQuery(Guid Id) : IRequest<Result<QuestionDto>>;

internal sealed class GetQuestionHandler(ApplicationDbContext db)
    : IRequestHandler<GetQuestionQuery, Result<QuestionDto>>
{
    public async Task<Result<QuestionDto>> Handle(
        GetQuestionQuery request, CancellationToken cancellationToken)
    {
        var question = await db.Set<Question>()
            .AsNoTracking()
            .Include(q => q.Options.OrderBy(o => o.SortOrder))
            .Include(q => q.QuestionTags)
            .FirstOrDefaultAsync(q => q.Id == request.Id, cancellationToken);

        if (question is null)
            return Result<QuestionDto>.Failure(Error.NotFound("Question", request.Id));

        return MapToDto(question);
    }

    internal static QuestionDto MapToDto(Question q) => new(
        q.Id,
        q.Stem,
        q.Explanation,
        q.ImageUrl,
        q.Difficulty.ToString(),
        q.Subject,
        q.Topic,
        q.Year,
        q.IsApproved,
        q.IsActive,
        q.SortOrder,
        q.QuestionBankId,
        q.Options.Select(o => new QuestionOptionDto(
            o.Id, o.Label, o.Text, o.IsCorrect, o.Explanation, o.SortOrder)).ToList(),
        q.QuestionTags.Select(qt => qt.Tag).ToList());
}

// ── Create Question ─────────────────────────────────────────────

public sealed record CreateQuestionCommand(CreateQuestionRequest Request) : IRequest<Result<QuestionDto>>;

internal sealed class CreateQuestionHandler(ApplicationDbContext db)
    : IRequestHandler<CreateQuestionCommand, Result<QuestionDto>>
{
    public async Task<Result<QuestionDto>> Handle(
        CreateQuestionCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;

        var bankExists = await db.Set<QuestionBank>()
            .AnyAsync(qb => qb.Id == req.QuestionBankId, cancellationToken);
        if (!bankExists)
            return Result<QuestionDto>.Failure(Error.NotFound("QuestionBank", req.QuestionBankId));

        if (!Enum.TryParse<DifficultyLevel>(req.Difficulty, true, out var difficulty))
            difficulty = DifficultyLevel.Medium;

        var question = Question.Create(
            req.Stem, req.QuestionBankId, req.Explanation, req.ImageUrl,
            difficulty, req.Subject, req.Topic, req.Year, req.SortOrder);

        // Add options
        if (req.Options is { Count: > 0 })
        {
            foreach (var opt in req.Options)
                question.AddOption(opt.Label, opt.Text, opt.IsCorrect, opt.Explanation);
        }

        db.Set<Question>().Add(question);

        // Add tags
        if (req.Tags is { Count: > 0 })
        {
            foreach (var tag in req.Tags.Distinct(StringComparer.OrdinalIgnoreCase))
                db.Set<QuestionTag>().Add(QuestionTag.Create(question.Id, tag));
        }

        await db.SaveChangesAsync(cancellationToken);

        // Reload with includes
        var loaded = await db.Set<Question>()
            .AsNoTracking()
            .Include(q => q.Options.OrderBy(o => o.SortOrder))
            .Include(q => q.QuestionTags)
            .FirstAsync(q => q.Id == question.Id, cancellationToken);

        return GetQuestionHandler.MapToDto(loaded);
    }
}

// ── Update Question ─────────────────────────────────────────────

public sealed record UpdateQuestionCommand(Guid Id, UpdateQuestionRequest Request) : IRequest<Result<QuestionDto>>;

internal sealed class UpdateQuestionHandler(ApplicationDbContext db)
    : IRequestHandler<UpdateQuestionCommand, Result<QuestionDto>>
{
    public async Task<Result<QuestionDto>> Handle(
        UpdateQuestionCommand command, CancellationToken cancellationToken)
    {
        var question = await db.Set<Question>()
            .Include(q => q.Options)
            .Include(q => q.QuestionTags)
            .FirstOrDefaultAsync(q => q.Id == command.Id, cancellationToken);

        if (question is null)
            return Result<QuestionDto>.Failure(Error.NotFound("Question", command.Id));

        var req = command.Request;

        if (!Enum.TryParse<DifficultyLevel>(req.Difficulty, true, out var difficulty))
            difficulty = DifficultyLevel.Medium;

        question.Update(req.Stem, req.Explanation, req.ImageUrl,
            difficulty, req.Subject, req.Topic, req.Year, req.SortOrder);

        // Replace options if provided
        if (req.Options is { Count: > 0 })
        {
            question.SetOptions(req.Options.Select(o => (o.Label, o.Text, o.IsCorrect, o.Explanation)));
        }

        // Replace tags if provided
        if (req.Tags is not null)
        {
            db.Set<QuestionTag>().RemoveRange(question.QuestionTags);
            foreach (var tag in req.Tags.Distinct(StringComparer.OrdinalIgnoreCase))
                db.Set<QuestionTag>().Add(QuestionTag.Create(question.Id, tag));
        }

        await db.SaveChangesAsync(cancellationToken);

        // Reload
        var loaded = await db.Set<Question>()
            .AsNoTracking()
            .Include(q => q.Options.OrderBy(o => o.SortOrder))
            .Include(q => q.QuestionTags)
            .FirstAsync(q => q.Id == question.Id, cancellationToken);

        return GetQuestionHandler.MapToDto(loaded);
    }
}

// ── Delete Question ─────────────────────────────────────────────

public sealed record DeleteQuestionCommand(Guid Id) : IRequest<Result>;

internal sealed class DeleteQuestionHandler(ApplicationDbContext db)
    : IRequestHandler<DeleteQuestionCommand, Result>
{
    public async Task<Result> Handle(
        DeleteQuestionCommand command, CancellationToken cancellationToken)
    {
        var question = await db.Set<Question>()
            .FirstOrDefaultAsync(q => q.Id == command.Id, cancellationToken);

        if (question is null)
            return Result.Failure(Error.NotFound("Question", command.Id));

        question.SoftDelete();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

// ── Approve / Reject ────────────────────────────────────────────

public sealed record ApproveQuestionCommand(Guid Id) : IRequest<Result>;

internal sealed class ApproveQuestionHandler(ApplicationDbContext db)
    : IRequestHandler<ApproveQuestionCommand, Result>
{
    public async Task<Result> Handle(
        ApproveQuestionCommand command, CancellationToken cancellationToken)
    {
        var question = await db.Set<Question>()
            .FirstOrDefaultAsync(q => q.Id == command.Id, cancellationToken);

        if (question is null)
            return Result.Failure(Error.NotFound("Question", command.Id));

        question.Approve();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
