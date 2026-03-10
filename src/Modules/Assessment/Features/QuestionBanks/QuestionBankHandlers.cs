using FAME.Infrastructure.Persistence;
using FAME.Modules.Assessment.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Assessment.Features.QuestionBanks;

// ── List ────────────────────────────────────────────────────────

public sealed record ListQuestionBanksQuery(bool IncludeInactive = false) : IRequest<IReadOnlyList<QuestionBankDto>>;

internal sealed class ListQuestionBanksHandler(ApplicationDbContext db)
    : IRequestHandler<ListQuestionBanksQuery, IReadOnlyList<QuestionBankDto>>
{
    public async Task<IReadOnlyList<QuestionBankDto>> Handle(
        ListQuestionBanksQuery request, CancellationToken cancellationToken)
    {
        var query = db.Set<QuestionBank>().AsNoTracking();

        if (!request.IncludeInactive)
            query = query.Where(qb => qb.IsActive);

        return await query
            .OrderBy(qb => qb.SortOrder)
            .ThenBy(qb => qb.Name)
            .Select(qb => new QuestionBankDto(
                qb.Id,
                qb.Name,
                qb.Slug,
                qb.Description,
                qb.ExamTrackId,
                qb.IsActive,
                qb.SortOrder,
                qb.Questions.Count))
            .ToListAsync(cancellationToken);
    }
}

// ── Get By Id ───────────────────────────────────────────────────

public sealed record GetQuestionBankQuery(Guid Id) : IRequest<Result<QuestionBankDto>>;

internal sealed class GetQuestionBankHandler(ApplicationDbContext db)
    : IRequestHandler<GetQuestionBankQuery, Result<QuestionBankDto>>
{
    public async Task<Result<QuestionBankDto>> Handle(
        GetQuestionBankQuery request, CancellationToken cancellationToken)
    {
        var dto = await db.Set<QuestionBank>()
            .AsNoTracking()
            .Where(qb => qb.Id == request.Id)
            .Select(qb => new QuestionBankDto(
                qb.Id,
                qb.Name,
                qb.Slug,
                qb.Description,
                qb.ExamTrackId,
                qb.IsActive,
                qb.SortOrder,
                qb.Questions.Count))
            .FirstOrDefaultAsync(cancellationToken);

        return dto is null
            ? Result<QuestionBankDto>.Failure(Error.NotFound("QuestionBank", request.Id))
            : dto;
    }
}

// ── Create ──────────────────────────────────────────────────────

public sealed record CreateQuestionBankCommand(CreateQuestionBankRequest Request)
    : IRequest<Result<QuestionBankDto>>;

internal sealed class CreateQuestionBankHandler(ApplicationDbContext db)
    : IRequestHandler<CreateQuestionBankCommand, Result<QuestionBankDto>>
{
    public async Task<Result<QuestionBankDto>> Handle(
        CreateQuestionBankCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;

        var slugExists = await db.Set<QuestionBank>()
            .AnyAsync(qb => qb.Slug == req.Slug, cancellationToken);
        if (slugExists)
            return Result<QuestionBankDto>.Failure(Error.Conflict($"Slug '{req.Slug}' is already in use."));

        var entity = QuestionBank.Create(req.Name, req.Slug, req.Description, req.ExamTrackId, req.SortOrder);
        db.Set<QuestionBank>().Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return new QuestionBankDto(entity.Id, entity.Name, entity.Slug, entity.Description,
            entity.ExamTrackId, entity.IsActive, entity.SortOrder, 0);
    }
}

// ── Update ──────────────────────────────────────────────────────

public sealed record UpdateQuestionBankCommand(Guid Id, UpdateQuestionBankRequest Request)
    : IRequest<Result<QuestionBankDto>>;

internal sealed class UpdateQuestionBankHandler(ApplicationDbContext db)
    : IRequestHandler<UpdateQuestionBankCommand, Result<QuestionBankDto>>
{
    public async Task<Result<QuestionBankDto>> Handle(
        UpdateQuestionBankCommand command, CancellationToken cancellationToken)
    {
        var entity = await db.Set<QuestionBank>()
            .Include(qb => qb.Questions)
            .FirstOrDefaultAsync(qb => qb.Id == command.Id, cancellationToken);

        if (entity is null)
            return Result<QuestionBankDto>.Failure(Error.NotFound("QuestionBank", command.Id));

        var req = command.Request;

        var slugExists = await db.Set<QuestionBank>()
            .AnyAsync(qb => qb.Slug == req.Slug && qb.Id != command.Id, cancellationToken);
        if (slugExists)
            return Result<QuestionBankDto>.Failure(Error.Conflict($"Slug '{req.Slug}' is already in use."));

        entity.Update(req.Name, req.Slug, req.Description, req.ExamTrackId, req.SortOrder);
        await db.SaveChangesAsync(cancellationToken);

        return new QuestionBankDto(entity.Id, entity.Name, entity.Slug, entity.Description,
            entity.ExamTrackId, entity.IsActive, entity.SortOrder, entity.Questions.Count);
    }
}

// ── Delete ──────────────────────────────────────────────────────

public sealed record DeleteQuestionBankCommand(Guid Id) : IRequest<Result>;

internal sealed class DeleteQuestionBankHandler(ApplicationDbContext db)
    : IRequestHandler<DeleteQuestionBankCommand, Result>
{
    public async Task<Result> Handle(
        DeleteQuestionBankCommand command, CancellationToken cancellationToken)
    {
        var entity = await db.Set<QuestionBank>()
            .FirstOrDefaultAsync(qb => qb.Id == command.Id, cancellationToken);

        if (entity is null)
            return Result.Failure(Error.NotFound("QuestionBank", command.Id));

        var hasQuestions = await db.Set<Question>()
            .AnyAsync(q => q.QuestionBankId == command.Id, cancellationToken);
        if (hasQuestions)
            return Result.Failure(Error.Conflict("Cannot delete a question bank that contains questions. Remove questions first."));

        entity.SoftDelete();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
