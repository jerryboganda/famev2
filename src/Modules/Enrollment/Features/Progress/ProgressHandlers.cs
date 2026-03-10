using FAME.Infrastructure.Persistence;
using FAME.Modules.Enrollment.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Enrollment.Features.Progress;

// ── Get Course Progress ─────────────────────────────────────────

public sealed record GetCourseProgressQuery(Guid StudentId, Guid CourseId)
    : IRequest<Result<CourseProgressDto>>;

internal sealed class GetCourseProgressHandler(ApplicationDbContext db)
    : IRequestHandler<GetCourseProgressQuery, Result<CourseProgressDto>>
{
    public async Task<Result<CourseProgressDto>> Handle(
        GetCourseProgressQuery request, CancellationToken cancellationToken)
    {
        var progress = await db.Set<CourseProgress>()
            .AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.StudentId == request.StudentId && p.CourseId == request.CourseId,
                cancellationToken);

        if (progress is null)
            return Result<CourseProgressDto>.Failure(Error.NotFound("CourseProgress", $"{request.StudentId}/{request.CourseId}"));

        return MapToDto(progress);
    }

    internal static CourseProgressDto MapToDto(CourseProgress p) => new(
        p.Id, p.StudentId, p.CourseId, p.TotalLectures, p.CompletedLectures,
        p.PercentComplete, p.LastAccessedAt, p.LastLectureId,
        p.LastPositionSeconds, p.TotalTimeSeconds, p.IsCompleted, p.CompletedAt);
}

// ── List My Progress (all courses) ──────────────────────────────

public sealed record ListMyProgressQuery(Guid StudentId) : IRequest<IReadOnlyList<CourseProgressDto>>;

internal sealed class ListMyProgressHandler(ApplicationDbContext db)
    : IRequestHandler<ListMyProgressQuery, IReadOnlyList<CourseProgressDto>>
{
    public async Task<IReadOnlyList<CourseProgressDto>> Handle(
        ListMyProgressQuery request, CancellationToken cancellationToken)
    {
        return await db.Set<CourseProgress>()
            .AsNoTracking()
            .Where(p => p.StudentId == request.StudentId)
            .OrderByDescending(p => p.LastAccessedAt)
            .Select(p => new CourseProgressDto(
                p.Id, p.StudentId, p.CourseId, p.TotalLectures, p.CompletedLectures,
                p.PercentComplete, p.LastAccessedAt, p.LastLectureId,
                p.LastPositionSeconds, p.TotalTimeSeconds, p.IsCompleted, p.CompletedAt))
            .ToListAsync(cancellationToken);
    }
}

// ── Update Progress (heartbeat / position update) ───────────────

public sealed record UpdateProgressCommand(Guid StudentId, UpdateProgressRequest Request)
    : IRequest<Result<CourseProgressDto>>;

internal sealed class UpdateProgressHandler(ApplicationDbContext db)
    : IRequestHandler<UpdateProgressCommand, Result<CourseProgressDto>>
{
    public async Task<Result<CourseProgressDto>> Handle(
        UpdateProgressCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;

        var progress = await db.Set<CourseProgress>()
            .FirstOrDefaultAsync(p =>
                p.StudentId == command.StudentId && p.CourseId == req.CourseId,
                cancellationToken);

        if (progress is null)
        {
            // Auto-create progress entry on first access
            progress = CourseProgress.Create(command.StudentId, req.CourseId, 0);
            db.Set<CourseProgress>().Add(progress);
        }

        progress.UpdateAccess(req.LectureId, req.PositionSeconds, req.TimeSpent);
        await db.SaveChangesAsync(cancellationToken);

        return GetCourseProgressHandler.MapToDto(progress);
    }
}

// ── Complete Lecture ─────────────────────────────────────────────

public sealed record CompleteLectureCommand(Guid StudentId, CompleteLectureRequest Request)
    : IRequest<Result<CourseProgressDto>>;

internal sealed class CompleteLectureHandler(ApplicationDbContext db)
    : IRequestHandler<CompleteLectureCommand, Result<CourseProgressDto>>
{
    public async Task<Result<CourseProgressDto>> Handle(
        CompleteLectureCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;

        var progress = await db.Set<CourseProgress>()
            .Include(p => p.LectureProgress)
            .FirstOrDefaultAsync(p =>
                p.StudentId == command.StudentId && p.CourseId == req.CourseId,
                cancellationToken);

        if (progress is null)
        {
            progress = CourseProgress.Create(command.StudentId, req.CourseId, 0);
            db.Set<CourseProgress>().Add(progress);
        }

        progress.MarkLectureCompleted(req.LectureId);
        await db.SaveChangesAsync(cancellationToken);

        return GetCourseProgressHandler.MapToDto(progress);
    }
}
