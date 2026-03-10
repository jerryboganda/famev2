using FAME.Infrastructure.Notifications;
using FAME.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FAME.Infrastructure.Jobs;

/// <summary>
/// Background job that creates in-app notifications for all active users
/// when an announcement is published.
/// </summary>
public sealed partial class AnnouncementNotificationJob
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly INotificationPusher _pusher;
    private readonly ILogger<AnnouncementNotificationJob> _logger;

    public AnnouncementNotificationJob(
        IServiceScopeFactory scopeFactory,
        INotificationPusher pusher,
        ILogger<AnnouncementNotificationJob> logger)
    {
        _scopeFactory = scopeFactory;
        _pusher = pusher;
        _logger = logger;
    }

    public async Task NotifyAsync(Guid announcementId, string title, string content)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var message = content.Length > 200 ? content[..200] + "..." : content;
        var now = DateTime.UtcNow;

        // Bulk-insert notifications for all confirmed, non-locked users using raw SQL
        var count = await db.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO notifications ("Id", "UserId", "Title", "Message", "Type", "IsRead", "ActionUrl", "CreatedAt", "UpdatedAt")
            SELECT gen_random_uuid(), u."Id", {title}, {message}, 7, false, {$"/announcements/{announcementId}"}, {now}, {now}
            FROM users u
            WHERE u."EmailConfirmed" = true
              AND (u."LockoutEnd" IS NULL OR u."LockoutEnd" <= {now})
            """);

        // Push real-time notification to all connected clients
        await _pusher.PushToAllAsync(new NotificationPayload(
            Guid.NewGuid(), title, message,
            "Announcement", $"/announcements/{announcementId}",
            now));

        LogNotificationsSent(count, announcementId);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "[JOB] Created {Count} notifications for announcement {AnnouncementId}")]
    private partial void LogNotificationsSent(int count, Guid announcementId);
}
