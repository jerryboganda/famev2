using FAME.Infrastructure.Persistence;
using FAME.Modules.Assessment.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Assessment.Features.Exams;

// ── List Exams ──────────────────────────────────────────────────

public sealed record ListExamsQuery(
    Guid? ExamTrackId = null,
    string? Status = null,
    string? Type = null,
    string? Search = null,
    Guid? After = null,
    int PageSize = 20) : IRequest<PagedList<ExamListDto>>;

internal sealed class ListExamsHandler(ApplicationDbContext db)
    : IRequestHandler<ListExamsQuery, PagedList<ExamListDto>>
{
    public async Task<PagedList<ExamListDto>> Handle(
        ListExamsQuery request, CancellationToken cancellationToken)
    {
        var query = db.Set<Exam>().AsNoTracking();

        if (request.ExamTrackId.HasValue)
            query = query.Where(e => e.ExamTrackId == request.ExamTrackId.Value);

        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<ExamStatus>(request.Status, true, out var status))
            query = query.Where(e => e.Status == status);

        if (!string.IsNullOrWhiteSpace(request.Type) &&
            Enum.TryParse<ExamType>(request.Type, true, out var type))
            query = query.Where(e => e.Type == type);

        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(e => EF.Functions.ILike(e.Title, $"%{request.Search}%"));

        var totalCount = await query.CountAsync(cancellationToken);

        if (request.After.HasValue)
            query = query.Where(e => e.Id.CompareTo(request.After.Value) > 0);

        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var items = await query
            .OrderBy(e => e.Id)
            .Take(pageSize + 1)
            .Select(e => new ExamListDto(
                e.Id,
                e.Title,
                e.Slug,
                e.Description,
                e.TotalQuestions,
                e.TimeLimitMinutes,
                e.PassingPercentage,
                e.Status.ToString(),
                e.Type.ToString(),
                e.ExamTrackId,
                e.CourseId,
                e.IsFeatured,
                e.IsAvailable))
            .ToListAsync(cancellationToken);

        Guid? nextCursor = items.Count > pageSize ? items[pageSize].Id : null;
        if (items.Count > pageSize)
            items.RemoveAt(pageSize);

        return PagedList<ExamListDto>.Create(items, totalCount, pageSize, nextCursor);
    }
}

// ── Get Exam By Id ──────────────────────────────────────────────

public sealed record GetExamQuery(Guid Id) : IRequest<Result<ExamDetailDto>>;

internal sealed class GetExamHandler(ApplicationDbContext db)
    : IRequestHandler<GetExamQuery, Result<ExamDetailDto>>
{
    public async Task<Result<ExamDetailDto>> Handle(
        GetExamQuery request, CancellationToken cancellationToken)
    {
        var exam = await db.Set<Exam>()
            .AsNoTracking()
            .Include(e => e.ExamQuestions)
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (exam is null)
            return Result<ExamDetailDto>.Failure(Error.NotFound("Exam", request.Id));

        return MapToDetailDto(exam);
    }

    internal static ExamDetailDto MapToDetailDto(Exam e) => new(
        e.Id, e.Title, e.Slug, e.Description, e.TotalQuestions,
        e.TimeLimitMinutes, e.PassingPercentage,
        e.ShuffleQuestions, e.ShuffleOptions,
        e.ShowAnswersAfterSubmission, e.ShowExplanations,
        e.MaxAttempts, e.Status.ToString(), e.Type.ToString(),
        e.PublishedAt, e.AvailableFrom, e.AvailableUntil,
        e.ExamTrackId, e.QuestionBankId, e.CourseId,
        e.IsFeatured, e.IsAvailable,
        e.ExamQuestions.Count);
}

// ── Get Exam By Slug ────────────────────────────────────────────

public sealed record GetExamBySlugQuery(string Slug) : IRequest<Result<ExamDetailDto>>;

internal sealed class GetExamBySlugHandler(ApplicationDbContext db)
    : IRequestHandler<GetExamBySlugQuery, Result<ExamDetailDto>>
{
    public async Task<Result<ExamDetailDto>> Handle(
        GetExamBySlugQuery request, CancellationToken cancellationToken)
    {
        var exam = await db.Set<Exam>()
            .AsNoTracking()
            .Include(e => e.ExamQuestions)
            .FirstOrDefaultAsync(e => e.Slug == request.Slug, cancellationToken);

        if (exam is null)
            return Result<ExamDetailDto>.Failure(Error.NotFound("Exam", request.Slug));

        return GetExamHandler.MapToDetailDto(exam);
    }
}

// ── Create Exam ─────────────────────────────────────────────────

public sealed record CreateExamCommand(CreateExamRequest Request) : IRequest<Result<ExamDetailDto>>;

internal sealed class CreateExamHandler(ApplicationDbContext db)
    : IRequestHandler<CreateExamCommand, Result<ExamDetailDto>>
{
    public async Task<Result<ExamDetailDto>> Handle(
        CreateExamCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;

        var slugExists = await db.Set<Exam>()
            .AnyAsync(e => e.Slug == req.Slug, cancellationToken);
        if (slugExists)
            return Result<ExamDetailDto>.Failure(Error.Conflict($"Slug '{req.Slug}' is already in use."));

        if (!Enum.TryParse<ExamType>(req.Type, true, out var examType))
            examType = ExamType.Practice;

        var exam = Exam.Create(
            req.Title, req.Slug, req.TotalQuestions, examType,
            req.Description, req.TimeLimitMinutes, req.PassingPercentage,
            req.ShuffleQuestions, req.ShuffleOptions,
            req.ShowAnswersAfterSubmission, req.ShowExplanations,
            req.MaxAttempts, req.ExamTrackId, req.QuestionBankId, req.CourseId);

        db.Set<Exam>().Add(exam);
        await db.SaveChangesAsync(cancellationToken);

        return GetExamHandler.MapToDetailDto(exam);
    }
}

// ── Update Exam ─────────────────────────────────────────────────

public sealed record UpdateExamCommand(Guid Id, UpdateExamRequest Request) : IRequest<Result<ExamDetailDto>>;

internal sealed class UpdateExamHandler(ApplicationDbContext db)
    : IRequestHandler<UpdateExamCommand, Result<ExamDetailDto>>
{
    public async Task<Result<ExamDetailDto>> Handle(
        UpdateExamCommand command, CancellationToken cancellationToken)
    {
        var exam = await db.Set<Exam>()
            .Include(e => e.ExamQuestions)
            .FirstOrDefaultAsync(e => e.Id == command.Id, cancellationToken);

        if (exam is null)
            return Result<ExamDetailDto>.Failure(Error.NotFound("Exam", command.Id));

        var req = command.Request;

        var slugExists = await db.Set<Exam>()
            .AnyAsync(e => e.Slug == req.Slug && e.Id != command.Id, cancellationToken);
        if (slugExists)
            return Result<ExamDetailDto>.Failure(Error.Conflict($"Slug '{req.Slug}' is already in use."));

        if (!Enum.TryParse<ExamType>(req.Type, true, out var examType))
            examType = ExamType.Practice;

        exam.Update(req.Title, req.Slug, req.Description, req.TotalQuestions,
            req.TimeLimitMinutes, req.PassingPercentage,
            req.ShuffleQuestions, req.ShuffleOptions,
            req.ShowAnswersAfterSubmission, req.ShowExplanations,
            req.MaxAttempts, examType, req.ExamTrackId, req.QuestionBankId, req.CourseId);

        await db.SaveChangesAsync(cancellationToken);

        return GetExamHandler.MapToDetailDto(exam);
    }
}

// ── Publish Exam ────────────────────────────────────────────────

public sealed record PublishExamCommand(Guid Id) : IRequest<Result<ExamDetailDto>>;

internal sealed class PublishExamHandler(ApplicationDbContext db)
    : IRequestHandler<PublishExamCommand, Result<ExamDetailDto>>
{
    public async Task<Result<ExamDetailDto>> Handle(
        PublishExamCommand command, CancellationToken cancellationToken)
    {
        var exam = await db.Set<Exam>()
            .Include(e => e.ExamQuestions)
            .FirstOrDefaultAsync(e => e.Id == command.Id, cancellationToken);

        if (exam is null)
            return Result<ExamDetailDto>.Failure(Error.NotFound("Exam", command.Id));

        if (exam.ExamQuestions.Count == 0)
            return Result<ExamDetailDto>.Failure(Error.Validation("Cannot publish an exam with no questions assigned."));

        exam.Publish();
        await db.SaveChangesAsync(cancellationToken);

        return GetExamHandler.MapToDetailDto(exam);
    }
}

// ── Delete Exam ─────────────────────────────────────────────────

public sealed record DeleteExamCommand(Guid Id) : IRequest<Result>;

internal sealed class DeleteExamHandler(ApplicationDbContext db)
    : IRequestHandler<DeleteExamCommand, Result>
{
    public async Task<Result> Handle(
        DeleteExamCommand command, CancellationToken cancellationToken)
    {
        var exam = await db.Set<Exam>()
            .FirstOrDefaultAsync(e => e.Id == command.Id, cancellationToken);

        if (exam is null)
            return Result.Failure(Error.NotFound("Exam", command.Id));

        exam.SoftDelete();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
