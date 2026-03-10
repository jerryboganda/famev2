namespace FAME.Modules.Communication.Features;

// ── Notification DTOs ──────────────────────────────────────

public sealed record NotificationDto(
    Guid Id,
    string Title,
    string Message,
    string Type,
    bool IsRead,
    DateTime? ReadAt,
    string? ActionUrl,
    DateTimeOffset CreatedAt);

// ── Announcement DTOs ──────────────────────────────────────

public sealed record AnnouncementDto(
    Guid Id,
    string Title,
    string Content,
    string Audience,
    bool IsPublished,
    DateTime? PublishedAt,
    DateTime? ExpiresAt,
    bool IsPinned,
    bool IsActive,
    DateTimeOffset CreatedAt);

public sealed record CreateAnnouncementRequest(
    string Title,
    string Content,
    string Audience,
    DateTime? ExpiresAt,
    bool IsPinned);

public sealed record UpdateAnnouncementRequest(
    string Title,
    string Content,
    string Audience,
    DateTime? ExpiresAt,
    bool IsPinned);

// ── Support Ticket DTOs ────────────────────────────────────

public sealed record TicketListItemDto(
    Guid Id,
    string Subject,
    string Status,
    string Priority,
    string Category,
    Guid StudentId,
    Guid? AssignedToId,
    int MessageCount,
    DateTimeOffset CreatedAt);

public sealed record TicketDetailDto(
    Guid Id,
    string Subject,
    string Status,
    string Priority,
    string Category,
    Guid StudentId,
    Guid? AssignedToId,
    DateTime? ResolvedAt,
    DateTime? ClosedAt,
    DateTimeOffset CreatedAt,
    List<TicketMessageDto> Messages);

public sealed record TicketMessageDto(
    Guid Id,
    Guid SenderId,
    string Body,
    bool IsStaff,
    DateTime SentAt,
    string? AttachmentUrl);

public sealed record CreateTicketRequest(
    string Subject,
    string Category,
    string Priority,
    string Message);

public sealed record ReplyTicketRequest(string Body);

public sealed record AssignTicketRequest(Guid StaffId);

public sealed record MessageResponse(string Message);
