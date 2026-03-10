using FAME.Infrastructure.Persistence;
using FAME.Modules.Communication.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static FAME.Modules.Communication.Features.Notifications.NotificationMapper;

namespace FAME.Modules.Communication.Features.Notifications;

// ── Queries ────────────────────────────────────────────────

public sealed record ListMyNotificationsQuery(Guid UserId, bool UnreadOnly)
    : IRequest<List<NotificationDto>>;

public sealed record GetUnreadCountQuery(Guid UserId) : IRequest<int>;

// ── Commands ───────────────────────────────────────────────

public sealed record MarkNotificationReadCommand(Guid Id, Guid UserId) : IRequest<Result<NotificationDto>>;
public sealed record MarkAllReadCommand(Guid UserId) : IRequest<int>;
public sealed record DeleteNotificationCommand(Guid Id, Guid UserId) : IRequest<Result<MessageResponse>>;

// ── Handlers ───────────────────────────────────────────────

internal sealed class ListMyNotificationsHandler(ApplicationDbContext db)
    : IRequestHandler<ListMyNotificationsQuery, List<NotificationDto>>
{
    public async Task<List<NotificationDto>> Handle(
        ListMyNotificationsQuery request, CancellationToken ct)
    {
        var query = db.Set<Notification>()
            .Where(n => n.UserId == request.UserId)
            .AsNoTracking();

        if (request.UnreadOnly)
            query = query.Where(n => !n.IsRead);

        return await query
            .OrderByDescending(n => n.CreatedAt)
            .Take(100)
            .Select(n => MapToDto(n))
            .ToListAsync(ct);
    }
}

internal sealed class GetUnreadCountHandler(ApplicationDbContext db)
    : IRequestHandler<GetUnreadCountQuery, int>
{
    public Task<int> Handle(GetUnreadCountQuery request, CancellationToken ct)
    {
        return db.Set<Notification>()
            .CountAsync(n => n.UserId == request.UserId && !n.IsRead, ct);
    }
}

internal sealed class MarkNotificationReadHandler(ApplicationDbContext db)
    : IRequestHandler<MarkNotificationReadCommand, Result<NotificationDto>>
{
    public async Task<Result<NotificationDto>> Handle(
        MarkNotificationReadCommand request, CancellationToken ct)
    {
        var notification = await db.Set<Notification>()
            .FirstOrDefaultAsync(n => n.Id == request.Id && n.UserId == request.UserId, ct);

        if (notification is null)
            return Result<NotificationDto>.Failure(Error.NotFound("Notification", request.Id));

        notification.MarkRead();
        await db.SaveChangesAsync(ct);
        return Result<NotificationDto>.Success(MapToDto(notification));
    }
}

internal sealed class MarkAllReadHandler(ApplicationDbContext db)
    : IRequestHandler<MarkAllReadCommand, int>
{
    public async Task<int> Handle(MarkAllReadCommand request, CancellationToken ct)
    {
        var unread = await db.Set<Notification>()
            .Where(n => n.UserId == request.UserId && !n.IsRead)
            .ToListAsync(ct);

        foreach (var n in unread)
            n.MarkRead();

        await db.SaveChangesAsync(ct);
        return unread.Count;
    }
}

internal sealed class DeleteNotificationHandler(ApplicationDbContext db)
    : IRequestHandler<DeleteNotificationCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(
        DeleteNotificationCommand request, CancellationToken ct)
    {
        var notification = await db.Set<Notification>()
            .FirstOrDefaultAsync(n => n.Id == request.Id && n.UserId == request.UserId, ct);

        if (notification is null)
            return Result<MessageResponse>.Failure(Error.NotFound("Notification", request.Id));

        db.Set<Notification>().Remove(notification);
        await db.SaveChangesAsync(ct);
        return Result<MessageResponse>.Success(new MessageResponse("Notification deleted."));
    }
}

internal static class NotificationMapper
{
    public static NotificationDto MapToDto(Notification n) => new(
        n.Id, n.Title, n.Message, n.Type.ToString(),
        n.IsRead, n.ReadAt, n.ActionUrl, n.CreatedAt);
}
