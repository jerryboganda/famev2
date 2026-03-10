namespace FAME.Infrastructure.Notifications;

/// <summary>
/// Push real-time notifications to connected clients.
/// Abstracts the SignalR dependency so modules don't reference the API project.
/// </summary>
public interface INotificationPusher
{
    /// <summary>Push a notification to a specific user.</summary>
    Task PushToUserAsync(Guid userId, NotificationPayload payload, CancellationToken ct = default);

    /// <summary>Push a notification to all connected clients.</summary>
    Task PushToAllAsync(NotificationPayload payload, CancellationToken ct = default);
}

public sealed record NotificationPayload(
    Guid Id,
    string Title,
    string Message,
    string Type,
    string? ActionUrl,
    DateTime CreatedAt);
