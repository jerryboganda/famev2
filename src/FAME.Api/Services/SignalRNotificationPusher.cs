using FAME.Api.Hubs;
using FAME.Infrastructure.Notifications;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace FAME.Api.Services;

/// <summary>
/// Pushes real-time notifications via SignalR hub context.
/// Registered in DI as INotificationPusher.
/// </summary>
internal sealed partial class SignalRNotificationPusher(
    IHubContext<NotificationHub> hubContext,
    ILogger<SignalRNotificationPusher> logger) : INotificationPusher
{
    public async Task PushToUserAsync(
        Guid userId, NotificationPayload payload, CancellationToken ct = default)
    {
        var dto = new NotificationPushDto(
            payload.Id, payload.Title, payload.Message,
            payload.Type, payload.ActionUrl, payload.CreatedAt);

        await hubContext.Clients
            .Group($"user-{userId}")
            .SendAsync("ReceiveNotification", dto, ct);

        LogPushedToUser(userId, payload.Id);
    }

    public async Task PushToAllAsync(
        NotificationPayload payload, CancellationToken ct = default)
    {
        var dto = new NotificationPushDto(
            payload.Id, payload.Title, payload.Message,
            payload.Type, payload.ActionUrl, payload.CreatedAt);

        await hubContext.Clients.All.SendAsync("ReceiveNotification", dto, ct);

        LogPushedToAll(payload.Id);
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "[SignalR] Pushed notification {NotificationId} to user {UserId}")]
    private partial void LogPushedToUser(Guid userId, Guid notificationId);

    [LoggerMessage(Level = LogLevel.Debug, Message = "[SignalR] Pushed notification {NotificationId} to all")]
    private partial void LogPushedToAll(Guid notificationId);
}
