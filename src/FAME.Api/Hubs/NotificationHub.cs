using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace FAME.Api.Hubs;

/// <summary>
/// Real-time notification delivery hub.
/// Clients connect, get auto-joined to their user-specific group,
/// and receive pushed notifications.
/// </summary>
[Authorize]
public sealed class NotificationHub : Hub
{
    /// <summary>
    /// On connect, join the user to a group named after their user ID
    /// so we can push notifications to specific users.
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{userId}");
        }
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user-{userId}");
        }
        await base.OnDisconnectedAsync(exception);
    }
}

/// <summary>
/// Payload pushed to clients when a new notification arrives.
/// </summary>
public sealed record NotificationPushDto(
    Guid Id,
    string Title,
    string Message,
    string Type,
    string? ActionUrl,
    DateTime CreatedAt);
