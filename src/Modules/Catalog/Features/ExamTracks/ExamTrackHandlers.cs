using FAME.Infrastructure.Persistence;
using FAME.Modules.Catalog.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Catalog.Features.ExamTracks;

// ─── List ───────────────────────────────────────────────────

public sealed record ListExamTracksQuery(bool IncludeInactive = false) : IRequest<Result<IReadOnlyList<ExamTrackDto>>>;

public sealed class ListExamTracksHandler(ApplicationDbContext db)
    : IRequestHandler<ListExamTracksQuery, Result<IReadOnlyList<ExamTrackDto>>>
{
    public async Task<Result<IReadOnlyList<ExamTrackDto>>> Handle(
        ListExamTracksQuery request, CancellationToken cancellationToken)
    {
        var query = db.Set<ExamTrack>().AsNoTracking();

        if (!request.IncludeInactive)
        {
            query = query.Where(e => e.IsActive);
        }

        var tracks = await query
            .OrderBy(e => e.SortOrder)
            .ThenBy(e => e.Name)
            .Select(e => new ExamTrackDto(
                e.Id,
                e.Name,
                e.Slug,
                e.Description,
                e.IconUrl,
                e.SortOrder,
                e.IsActive,
                e.Courses.Count(c => c.Status == CourseStatus.Published)))
            .ToListAsync(cancellationToken);

        return tracks;
    }
}

// ─── Get by ID ──────────────────────────────────────────────

public sealed record GetExamTrackQuery(Guid Id) : IRequest<Result<ExamTrackDto>>;

public sealed class GetExamTrackHandler(ApplicationDbContext db)
    : IRequestHandler<GetExamTrackQuery, Result<ExamTrackDto>>
{
    public async Task<Result<ExamTrackDto>> Handle(
        GetExamTrackQuery request, CancellationToken cancellationToken)
    {
        var track = await db.Set<ExamTrack>()
            .AsNoTracking()
            .Where(e => e.Id == request.Id)
            .Select(e => new ExamTrackDto(
                e.Id,
                e.Name,
                e.Slug,
                e.Description,
                e.IconUrl,
                e.SortOrder,
                e.IsActive,
                e.Courses.Count(c => c.Status == CourseStatus.Published)))
            .FirstOrDefaultAsync(cancellationToken);

        return track is not null
            ? track
            : Error.NotFound(nameof(ExamTrack), request.Id);
    }
}

// ─── Create ─────────────────────────────────────────────────

public sealed record CreateExamTrackCommand(CreateExamTrackRequest Data) : IRequest<Result<ExamTrackDto>>;

public sealed class CreateExamTrackHandler(ApplicationDbContext db)
    : IRequestHandler<CreateExamTrackCommand, Result<ExamTrackDto>>
{
    public async Task<Result<ExamTrackDto>> Handle(
        CreateExamTrackCommand request, CancellationToken cancellationToken)
    {
        var slugExists = await db.Set<ExamTrack>()
            .AnyAsync(e => e.Slug == request.Data.Slug, cancellationToken);

        if (slugExists)
        {
            return Error.Conflict($"An exam track with slug '{request.Data.Slug}' already exists.");
        }

        var track = ExamTrack.Create(
            request.Data.Name,
            request.Data.Slug,
            request.Data.Description,
            request.Data.IconUrl,
            request.Data.SortOrder);

        db.Set<ExamTrack>().Add(track);
        await db.SaveChangesAsync(cancellationToken);

        return new ExamTrackDto(
            track.Id,
            track.Name,
            track.Slug,
            track.Description,
            track.IconUrl,
            track.SortOrder,
            track.IsActive,
            0);
    }
}

// ─── Update ─────────────────────────────────────────────────

public sealed record UpdateExamTrackCommand(Guid Id, UpdateExamTrackRequest Data) : IRequest<Result<ExamTrackDto>>;

public sealed class UpdateExamTrackHandler(ApplicationDbContext db)
    : IRequestHandler<UpdateExamTrackCommand, Result<ExamTrackDto>>
{
    public async Task<Result<ExamTrackDto>> Handle(
        UpdateExamTrackCommand request, CancellationToken cancellationToken)
    {
        var track = await db.Set<ExamTrack>()
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (track is null)
        {
            return Error.NotFound(nameof(ExamTrack), request.Id);
        }

        var slugTaken = await db.Set<ExamTrack>()
            .AnyAsync(e => e.Slug == request.Data.Slug && e.Id != request.Id, cancellationToken);

        if (slugTaken)
        {
            return Error.Conflict($"An exam track with slug '{request.Data.Slug}' already exists.");
        }

        track.Update(
            request.Data.Name,
            request.Data.Slug,
            request.Data.Description,
            request.Data.IconUrl,
            request.Data.SortOrder);

        await db.SaveChangesAsync(cancellationToken);

        var courseCount = await db.Set<Course>()
            .CountAsync(c => c.ExamTrackId == track.Id && c.Status == CourseStatus.Published, cancellationToken);

        return new ExamTrackDto(
            track.Id,
            track.Name,
            track.Slug,
            track.Description,
            track.IconUrl,
            track.SortOrder,
            track.IsActive,
            courseCount);
    }
}

// ─── Delete ─────────────────────────────────────────────────

public sealed record DeleteExamTrackCommand(Guid Id) : IRequest<Result>;

public sealed class DeleteExamTrackHandler(ApplicationDbContext db)
    : IRequestHandler<DeleteExamTrackCommand, Result>
{
    public async Task<Result> Handle(
        DeleteExamTrackCommand request, CancellationToken cancellationToken)
    {
        var track = await db.Set<ExamTrack>()
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (track is null)
        {
            return Error.NotFound(nameof(ExamTrack), request.Id);
        }

        var hasCourses = await db.Set<Course>()
            .AnyAsync(c => c.ExamTrackId == request.Id, cancellationToken);

        if (hasCourses)
        {
            return Error.Conflict("Cannot delete an exam track that has courses. Remove courses first.");
        }

        track.SoftDelete();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
