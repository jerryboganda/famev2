using FAME.SharedKernel.Domain;

namespace FAME.Modules.Communication.Domain;

public enum NotificationType
{
    Info,
    Success,
    Warning,
    Alert,
    Enrollment,
    Payment,
    ExamResult,
    Announcement
}

/// <summary>
/// System notification delivered to a specific user.
/// </summary>
public sealed class Notification : AuditableEntity
{
    public Guid UserId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public NotificationType Type { get; private set; }
    public bool IsRead { get; private set; }
    public DateTime? ReadAt { get; private set; }

    /// <summary>Optional deep-link target, e.g. "/exams/results/abc"</summary>
    public string? ActionUrl { get; private set; }

    private Notification() { }

    public static Notification Create(
        Guid userId, string title, string message,
        NotificationType type, string? actionUrl = null)
    {
        return new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            ActionUrl = actionUrl,
            IsRead = false
        };
    }

    public void MarkRead()
    {
        if (!IsRead)
        {
            IsRead = true;
            ReadAt = DateTime.UtcNow;
        }
    }

    public void MarkUnread()
    {
        IsRead = false;
        ReadAt = null;
    }
}
