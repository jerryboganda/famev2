using FAME.Infrastructure.Persistence;
using FAME.Modules.Catalog.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Catalog.Features.Courses;

// ─── List Courses ───────────────────────────────────────────

public sealed record ListCoursesQuery(
    Guid? ExamTrackId = null,
    CourseStatus? Status = null,
    string? Search = null,
    int PageSize = 20,
    Guid? After = null) : IRequest<Result<PagedList<CourseListDto>>>;

public sealed class ListCoursesHandler(ApplicationDbContext db)
    : IRequestHandler<ListCoursesQuery, Result<PagedList<CourseListDto>>>
{
    public async Task<Result<PagedList<CourseListDto>>> Handle(
        ListCoursesQuery request, CancellationToken cancellationToken)
    {
        var query = db.Set<Course>()
            .AsNoTracking()
            .Include(c => c.ExamTrack)
            .AsQueryable();

        if (request.ExamTrackId.HasValue)
        {
            query = query.Where(c => c.ExamTrackId == request.ExamTrackId.Value);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(c => c.Status == request.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search;
            query = query.Where(c =>
                EF.Functions.ILike(c.Title, $"%{search}%") ||
                (c.Subtitle != null && EF.Functions.ILike(c.Subtitle, $"%{search}%")));
        }

        if (request.After.HasValue)
        {
            query = query.Where(c => c.Id.CompareTo(request.After.Value) > 0);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var items = await query
            .OrderBy(c => c.SortOrder)
            .ThenByDescending(c => c.CreatedAt)
            .Take(pageSize + 1)
            .Select(c => new CourseListDto(
                c.Id,
                c.Title,
                c.Slug,
                c.Subtitle,
                c.ThumbnailUrl,
                c.Level,
                c.DurationMinutes,
                c.LectureCount,
                c.PricePkr,
                c.PriceUsd,
                c.Status,
                c.IsFeatured,
                c.InstructorName,
                c.ExamTrackId,
                c.ExamTrack.Name,
                c.PublishedAt))
            .ToListAsync(cancellationToken);

        Guid? nextCursor = null;
        if (items.Count > pageSize)
        {
            nextCursor = items[pageSize - 1].Id;
            items = items.Take(pageSize).ToList();
        }

        return PagedList<CourseListDto>.Create(items, totalCount, pageSize, nextCursor);
    }
}

// ─── Get Course Detail ──────────────────────────────────────

public sealed record GetCourseQuery(Guid Id) : IRequest<Result<CourseDetailDto>>;

public sealed class GetCourseHandler(ApplicationDbContext db)
    : IRequestHandler<GetCourseQuery, Result<CourseDetailDto>>
{
    public async Task<Result<CourseDetailDto>> Handle(
        GetCourseQuery request, CancellationToken cancellationToken)
    {
        var course = await db.Set<Course>()
            .AsNoTracking()
            .Include(c => c.ExamTrack)
            .Include(c => c.Sections.OrderBy(s => s.SortOrder))
                .ThenInclude(s => s.Lectures.OrderBy(l => l.SortOrder))
                    .ThenInclude(l => l.Resources.OrderBy(r => r.SortOrder))
            .Include(c => c.CourseTags)
                .ThenInclude(ct => ct.Tag)
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (course is null)
        {
            return Error.NotFound(nameof(Course), request.Id);
        }

        return MapToDetailDto(course);
    }

    internal static CourseDetailDto MapToDetailDto(Course c)
    {
        return new CourseDetailDto(
            c.Id,
            c.Title,
            c.Slug,
            c.Subtitle,
            c.Description,
            c.ThumbnailUrl,
            c.PreviewVideoUrl,
            c.Level,
            c.DurationMinutes,
            c.LectureCount,
            c.PricePkr,
            c.PriceUsd,
            c.Status,
            c.IsFeatured,
            c.SortOrder,
            c.InstructorId,
            c.InstructorName,
            c.ExamTrackId,
            c.ExamTrack.Name,
            c.PublishedAt,
            c.CreatedAt,
            c.Sections.Select(s => new SectionDto(
                s.Id,
                s.Title,
                s.Description,
                s.SortOrder,
                s.IsPublished,
                s.Lectures.Select(l => new LectureDto(
                    l.Id,
                    l.Title,
                    l.Description,
                    l.Type,
                    l.VideoUrl,
                    l.DurationMinutes,
                    l.IsFreePreview,
                    l.IsPublished,
                    l.SortOrder,
                    l.Resources.Select(r => new ResourceDto(
                        r.Id,
                        r.FileName,
                        r.OriginalFileName,
                        r.Url,
                        r.ContentType,
                        r.SizeBytes,
                        r.Type,
                        r.SortOrder
                    )).ToList()
                )).ToList()
            )).ToList(),
            c.CourseTags.Select(ct => ct.Tag.Name).ToList());
    }
}

// ─── Get Course by Slug (public) ────────────────────────────

public sealed record GetCourseBySlugQuery(string Slug) : IRequest<Result<CourseDetailDto>>;

public sealed class GetCourseBySlugHandler(ApplicationDbContext db)
    : IRequestHandler<GetCourseBySlugQuery, Result<CourseDetailDto>>
{
    public async Task<Result<CourseDetailDto>> Handle(
        GetCourseBySlugQuery request, CancellationToken cancellationToken)
    {
        var course = await db.Set<Course>()
            .AsNoTracking()
            .Include(c => c.ExamTrack)
            .Include(c => c.Sections.OrderBy(s => s.SortOrder))
                .ThenInclude(s => s.Lectures.OrderBy(l => l.SortOrder))
                    .ThenInclude(l => l.Resources.OrderBy(r => r.SortOrder))
            .Include(c => c.CourseTags)
                .ThenInclude(ct => ct.Tag)
            .FirstOrDefaultAsync(c => c.Slug == request.Slug, cancellationToken);

        if (course is null)
        {
            return Error.NotFound(nameof(Course), request.Slug);
        }

        return GetCourseHandler.MapToDetailDto(course);
    }
}

// ─── Create Course ──────────────────────────────────────────

public sealed record CreateCourseCommand(CreateCourseRequest Data) : IRequest<Result<CourseDetailDto>>;

public sealed class CreateCourseHandler(ApplicationDbContext db)
    : IRequestHandler<CreateCourseCommand, Result<CourseDetailDto>>
{
    public async Task<Result<CourseDetailDto>> Handle(
        CreateCourseCommand request, CancellationToken cancellationToken)
    {
        var trackExists = await db.Set<ExamTrack>()
            .AnyAsync(e => e.Id == request.Data.ExamTrackId, cancellationToken);

        if (!trackExists)
        {
            return Error.NotFound(nameof(ExamTrack), request.Data.ExamTrackId);
        }

        var slugExists = await db.Set<Course>()
            .AnyAsync(c => c.Slug == request.Data.Slug, cancellationToken);

        if (slugExists)
        {
            return Error.Conflict($"A course with slug '{request.Data.Slug}' already exists.");
        }

        var course = Course.Create(
            request.Data.Title,
            request.Data.Slug,
            request.Data.ExamTrackId,
            request.Data.Subtitle,
            request.Data.Description,
            request.Data.ThumbnailUrl,
            request.Data.Level,
            request.Data.PricePkr,
            request.Data.PriceUsd,
            request.Data.InstructorId,
            request.Data.InstructorName);

        db.Set<Course>().Add(course);
        await db.SaveChangesAsync(cancellationToken);

        // Reload with navigation properties
        var created = await db.Set<Course>()
            .AsNoTracking()
            .Include(c => c.ExamTrack)
            .FirstAsync(c => c.Id == course.Id, cancellationToken);

        return new CourseDetailDto(
            created.Id,
            created.Title,
            created.Slug,
            created.Subtitle,
            created.Description,
            created.ThumbnailUrl,
            created.PreviewVideoUrl,
            created.Level,
            created.DurationMinutes,
            created.LectureCount,
            created.PricePkr,
            created.PriceUsd,
            created.Status,
            created.IsFeatured,
            created.SortOrder,
            created.InstructorId,
            created.InstructorName,
            created.ExamTrackId,
            created.ExamTrack.Name,
            created.PublishedAt,
            created.CreatedAt,
            [],
            []);
    }
}

// ─── Update Course ──────────────────────────────────────────

public sealed record UpdateCourseCommand(Guid Id, UpdateCourseRequest Data) : IRequest<Result<MessageResponse>>;

public sealed class UpdateCourseHandler(ApplicationDbContext db)
    : IRequestHandler<UpdateCourseCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(
        UpdateCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await db.Set<Course>()
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (course is null)
        {
            return Error.NotFound(nameof(Course), request.Id);
        }

        var slugTaken = await db.Set<Course>()
            .AnyAsync(c => c.Slug == request.Data.Slug && c.Id != request.Id, cancellationToken);

        if (slugTaken)
        {
            return Error.Conflict($"A course with slug '{request.Data.Slug}' already exists.");
        }

        course.Update(
            request.Data.Title,
            request.Data.Slug,
            request.Data.Subtitle,
            request.Data.Description,
            request.Data.ThumbnailUrl,
            request.Data.PreviewVideoUrl,
            request.Data.Level,
            request.Data.PricePkr,
            request.Data.PriceUsd,
            request.Data.InstructorId,
            request.Data.InstructorName,
            request.Data.IsFeatured,
            request.Data.SortOrder);

        await db.SaveChangesAsync(cancellationToken);

        return new MessageResponse("Course updated successfully.");
    }
}

// ─── Publish Course ─────────────────────────────────────────

public sealed record PublishCourseCommand(Guid Id) : IRequest<Result<MessageResponse>>;

public sealed class PublishCourseHandler(ApplicationDbContext db)
    : IRequestHandler<PublishCourseCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(
        PublishCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await db.Set<Course>()
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (course is null)
        {
            return Error.NotFound(nameof(Course), request.Id);
        }

        course.Publish();
        await db.SaveChangesAsync(cancellationToken);

        return new MessageResponse($"Course '{course.Title}' published.");
    }
}

// ─── Delete Course (soft) ───────────────────────────────────

public sealed record DeleteCourseCommand(Guid Id) : IRequest<Result>;

public sealed class DeleteCourseHandler(ApplicationDbContext db)
    : IRequestHandler<DeleteCourseCommand, Result>
{
    public async Task<Result> Handle(
        DeleteCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await db.Set<Course>()
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (course is null)
        {
            return Error.NotFound(nameof(Course), request.Id);
        }

        course.SoftDelete();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
