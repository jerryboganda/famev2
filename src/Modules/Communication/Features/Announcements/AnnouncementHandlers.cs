using FAME.Infrastructure.Persistence;
using FAME.Infrastructure.Jobs;
using FAME.Modules.Communication.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static FAME.Modules.Communication.Features.Announcements.AnnouncementMapper;

namespace FAME.Modules.Communication.Features.Announcements;

// ── Queries ────────────────────────────────────────────────

public sealed record ListAnnouncementsQuery(bool ActiveOnly, string? Audience)
    : IRequest<List<AnnouncementDto>>;

public sealed record GetAnnouncementQuery(Guid Id) : IRequest<Result<AnnouncementDto>>;

// ── Commands ───────────────────────────────────────────────

public sealed record CreateAnnouncementCommand(CreateAnnouncementRequest Request)
    : IRequest<Result<AnnouncementDto>>;

public sealed record UpdateAnnouncementCommand(Guid Id, UpdateAnnouncementRequest Request)
    : IRequest<Result<AnnouncementDto>>;

public sealed record PublishAnnouncementCommand(Guid Id) : IRequest<Result<AnnouncementDto>>;
public sealed record UnpublishAnnouncementCommand(Guid Id) : IRequest<Result<AnnouncementDto>>;
public sealed record DeleteAnnouncementCommand(Guid Id) : IRequest<Result<MessageResponse>>;

// ── Handlers ───────────────────────────────────────────────

internal sealed class ListAnnouncementsHandler(ApplicationDbContext db)
    : IRequestHandler<ListAnnouncementsQuery, List<AnnouncementDto>>
{
    public async Task<List<AnnouncementDto>> Handle(
        ListAnnouncementsQuery request, CancellationToken ct)
    {
        var query = db.Set<Announcement>().AsNoTracking();

        if (request.ActiveOnly)
        {
            var now = DateTime.UtcNow;
            query = query.Where(a => a.IsPublished &&
                (a.ExpiresAt == null || a.ExpiresAt > now));
        }

        if (!string.IsNullOrEmpty(request.Audience) &&
            Enum.TryParse<AnnouncementAudience>(request.Audience, true, out var audience))
        {
            query = query.Where(a => a.Audience == audience || a.Audience == AnnouncementAudience.All);
        }

        return await query
            .OrderByDescending(a => a.IsPinned)
            .ThenByDescending(a => a.CreatedAt)
            .Take(100)
            .Select(a => MapToDto(a))
            .ToListAsync(ct);
    }
}

internal sealed class GetAnnouncementHandler(ApplicationDbContext db)
    : IRequestHandler<GetAnnouncementQuery, Result<AnnouncementDto>>
{
    public async Task<Result<AnnouncementDto>> Handle(
        GetAnnouncementQuery request, CancellationToken ct)
    {
        var announcement = await db.Set<Announcement>()
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == request.Id, ct);

        return announcement is null
            ? Result<AnnouncementDto>.Failure(Error.NotFound("Announcement", request.Id))
            : Result<AnnouncementDto>.Success(MapToDto(announcement));
    }
}

internal sealed class CreateAnnouncementHandler(ApplicationDbContext db)
    : IRequestHandler<CreateAnnouncementCommand, Result<AnnouncementDto>>
{
    public async Task<Result<AnnouncementDto>> Handle(
        CreateAnnouncementCommand request, CancellationToken ct)
    {
        if (!Enum.TryParse<AnnouncementAudience>(request.Request.Audience, true, out var audience))
            return Result<AnnouncementDto>.Failure(Error.Validation("Invalid audience value."));

        var announcement = Announcement.Create(
            request.Request.Title,
            request.Request.Content,
            audience,
            request.Request.ExpiresAt,
            request.Request.IsPinned);

        db.Set<Announcement>().Add(announcement);
        await db.SaveChangesAsync(ct);
        return Result<AnnouncementDto>.Success(MapToDto(announcement));
    }
}

internal sealed class UpdateAnnouncementHandler(ApplicationDbContext db)
    : IRequestHandler<UpdateAnnouncementCommand, Result<AnnouncementDto>>
{
    public async Task<Result<AnnouncementDto>> Handle(
        UpdateAnnouncementCommand request, CancellationToken ct)
    {
        var announcement = await db.Set<Announcement>()
            .FirstOrDefaultAsync(a => a.Id == request.Id, ct);

        if (announcement is null)
            return Result<AnnouncementDto>.Failure(Error.NotFound("Announcement", request.Id));

        if (!Enum.TryParse<AnnouncementAudience>(request.Request.Audience, true, out var audience))
            return Result<AnnouncementDto>.Failure(Error.Validation("Invalid audience value."));

        announcement.Update(
            request.Request.Title,
            request.Request.Content,
            audience,
            request.Request.ExpiresAt,
            request.Request.IsPinned);

        await db.SaveChangesAsync(ct);
        return Result<AnnouncementDto>.Success(MapToDto(announcement));
    }
}

internal sealed class PublishAnnouncementHandler(ApplicationDbContext db, IJobService jobService)
    : IRequestHandler<PublishAnnouncementCommand, Result<AnnouncementDto>>
{
    public async Task<Result<AnnouncementDto>> Handle(
        PublishAnnouncementCommand request, CancellationToken ct)
    {
        var announcement = await db.Set<Announcement>()
            .FirstOrDefaultAsync(a => a.Id == request.Id, ct);

        if (announcement is null)
            return Result<AnnouncementDto>.Failure(Error.NotFound("Announcement", request.Id));

        announcement.Publish();
        await db.SaveChangesAsync(ct);

        // Fire-and-forget: create notifications for all active students
        jobService.Enqueue<AnnouncementNotificationJob>(
            job => job.NotifyAsync(announcement.Id, announcement.Title, announcement.Content));

        return Result<AnnouncementDto>.Success(MapToDto(announcement));
    }
}

internal sealed class UnpublishAnnouncementHandler(ApplicationDbContext db)
    : IRequestHandler<UnpublishAnnouncementCommand, Result<AnnouncementDto>>
{
    public async Task<Result<AnnouncementDto>> Handle(
        UnpublishAnnouncementCommand request, CancellationToken ct)
    {
        var announcement = await db.Set<Announcement>()
            .FirstOrDefaultAsync(a => a.Id == request.Id, ct);

        if (announcement is null)
            return Result<AnnouncementDto>.Failure(Error.NotFound("Announcement", request.Id));

        announcement.Unpublish();
        await db.SaveChangesAsync(ct);
        return Result<AnnouncementDto>.Success(MapToDto(announcement));
    }
}

internal sealed class DeleteAnnouncementHandler(ApplicationDbContext db)
    : IRequestHandler<DeleteAnnouncementCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(
        DeleteAnnouncementCommand request, CancellationToken ct)
    {
        var announcement = await db.Set<Announcement>()
            .FirstOrDefaultAsync(a => a.Id == request.Id, ct);

        if (announcement is null)
            return Result<MessageResponse>.Failure(Error.NotFound("Announcement", request.Id));

        db.Set<Announcement>().Remove(announcement);
        await db.SaveChangesAsync(ct);
        return Result<MessageResponse>.Success(new MessageResponse("Announcement deleted."));
    }
}

internal static class AnnouncementMapper
{
    public static AnnouncementDto MapToDto(Announcement a) => new(
        a.Id, a.Title, a.Content, a.Audience.ToString(),
        a.IsPublished, a.PublishedAt, a.ExpiresAt, a.IsPinned,
        a.IsActive, a.CreatedAt);
}
