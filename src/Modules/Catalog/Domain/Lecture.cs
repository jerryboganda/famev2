using FAME.SharedKernel.Domain;

namespace FAME.Modules.Catalog.Domain;

/// <summary>
/// An individual lesson within a section. Can be a video, text/HTML, or quiz.
/// Videos are stored in Cloudflare R2 or external providers (YouTube, Vimeo embeds).
/// </summary>
public sealed class Lecture : AuditableEntity
{
    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public LectureType Type { get; private set; } = LectureType.Video;

    /// <summary>Video URL or embed URL. Null for text-only lectures.</summary>
    public string? VideoUrl { get; private set; }

    /// <summary>Cloudflare Stream video UID for HLS playback. Null for external embeds.</summary>
    public string? VideoStreamId { get; private set; }

    /// <summary>HTML content for text/article-type lectures.</summary>
    public string? ContentHtml { get; private set; }

    /// <summary>Duration in minutes. Auto-set from video metadata when available.</summary>
    public int DurationMinutes { get; private set; }

    /// <summary>Whether this lecture is freely accessible without a subscription.</summary>
    public bool IsFreePreview { get; private set; }

    public bool IsPublished { get; private set; } = true;

    public int SortOrder { get; private set; }

    /// <summary>Foreign key to Section.</summary>
    public Guid SectionId { get; private set; }

    public Section Section { get; private set; } = null!;

    // Navigation — Resources (attachments / downloads)
    private readonly List<Resource> _resources = [];
    public IReadOnlyCollection<Resource> Resources => _resources.AsReadOnly();

    private Lecture() { } // EF Core

    public static Lecture Create(
        string title,
        Guid sectionId,
        LectureType type = LectureType.Video,
        string? description = null,
        string? videoUrl = null,
        string? videoStreamId = null,
        string? contentHtml = null,
        int durationMinutes = 0,
        bool isFreePreview = false,
        int sortOrder = 0)
    {
        return new Lecture
        {
            Title = title,
            SectionId = sectionId,
            Type = type,
            Description = description,
            VideoUrl = videoUrl,
            VideoStreamId = videoStreamId,
            ContentHtml = contentHtml,
            DurationMinutes = durationMinutes,
            IsFreePreview = isFreePreview,
            SortOrder = sortOrder
        };
    }

    public void Update(
        string title,
        string? description,
        LectureType type,
        string? videoUrl,
        string? videoStreamId,
        string? contentHtml,
        int durationMinutes,
        bool isFreePreview,
        bool isPublished,
        int sortOrder)
    {
        Title = title;
        Description = description;
        Type = type;
        VideoUrl = videoUrl;
        VideoStreamId = videoStreamId;
        ContentHtml = contentHtml;
        DurationMinutes = durationMinutes;
        IsFreePreview = isFreePreview;
        IsPublished = isPublished;
        SortOrder = sortOrder;
    }

    public void SetVideo(string videoUrl, string? streamId, int durationMinutes)
    {
        VideoUrl = videoUrl;
        VideoStreamId = streamId;
        DurationMinutes = durationMinutes;
    }

    public void AddResource(Resource resource)
    {
        _resources.Add(resource);
    }
}

public enum LectureType
{
    Video = 0,
    Text = 1,
    Quiz = 2,
    Pdf = 3
}
