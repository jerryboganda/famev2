using FAME.SharedKernel.Domain;

namespace FAME.Modules.Communication.Domain;

public enum AnnouncementAudience
{
    All,
    Students,
    Instructors,
    Admins
}

/// <summary>
/// Admin / instructor broadcast message visible to a target audience.
/// </summary>
public sealed class Announcement : AuditableEntity
{
    public string Title { get; private set; } = string.Empty;
    public string Content { get; private set; } = string.Empty;
    public AnnouncementAudience Audience { get; private set; }
    public bool IsPublished { get; private set; }
    public DateTime? PublishedAt { get; private set; }
    public DateTime? ExpiresAt { get; private set; }
    public bool IsPinned { get; private set; }

    private Announcement() { }

    public static Announcement Create(
        string title, string content,
        AnnouncementAudience audience,
        DateTime? expiresAt = null,
        bool isPinned = false)
    {
        return new Announcement
        {
            Title = title,
            Content = content,
            Audience = audience,
            ExpiresAt = expiresAt,
            IsPinned = isPinned,
            IsPublished = false
        };
    }

    public void Update(string title, string content, AnnouncementAudience audience,
        DateTime? expiresAt, bool isPinned)
    {
        Title = title;
        Content = content;
        Audience = audience;
        ExpiresAt = expiresAt;
        IsPinned = isPinned;
    }

    public void Publish()
    {
        IsPublished = true;
        PublishedAt = DateTime.UtcNow;
    }

    public void Unpublish()
    {
        IsPublished = false;
        PublishedAt = null;
    }

    public bool IsActive => IsPublished && (ExpiresAt == null || ExpiresAt > DateTime.UtcNow);
}
