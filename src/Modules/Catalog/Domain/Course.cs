using FAME.SharedKernel.Domain;

namespace FAME.Modules.Catalog.Domain;

/// <summary>
/// A course within an exam track (e.g. "Anatomy for PLAB 1", "Pharmacology Review").
/// Courses contain ordered sections of lectures and resources.
/// </summary>
public sealed class Course : SoftDeletableEntity, IHasDomainEvents
{
    public string Title { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string? Subtitle { get; private set; }

    public string? Description { get; private set; }

    public string? ThumbnailUrl { get; private set; }

    public string? PreviewVideoUrl { get; private set; }

    /// <summary>Difficulty level of the course.</summary>
    public DifficultyLevel Level { get; private set; } = DifficultyLevel.Beginner;

    /// <summary>Estimated total duration in minutes (recalculated from lectures).</summary>
    public int DurationMinutes { get; private set; }

    /// <summary>Number of published lectures (denormalized for performance).</summary>
    public int LectureCount { get; private set; }

    /// <summary>Price in PKR. Null = free.</summary>
    public decimal? PricePkr { get; private set; }

    /// <summary>Price in USD. Null = free.</summary>
    public decimal? PriceUsd { get; private set; }

    public CourseStatus Status { get; private set; } = CourseStatus.Draft;

    public DateTimeOffset? PublishedAt { get; private set; }

    public bool IsFeatured { get; private set; }

    public int SortOrder { get; private set; }

    /// <summary>Instructor user ID (FK to Identity.users).</summary>
    public Guid? InstructorId { get; private set; }

    public string? InstructorName { get; private set; }

    /// <summary>Foreign key to ExamTrack.</summary>
    public Guid ExamTrackId { get; private set; }

    public ExamTrack ExamTrack { get; private set; } = null!;

    // Navigation — Sections
    private readonly List<Section> _sections = [];
    public IReadOnlyCollection<Section> Sections => _sections.AsReadOnly();

    // Navigation — Tags
    private readonly List<CourseTag> _courseTags = [];
    public IReadOnlyCollection<CourseTag> CourseTags => _courseTags.AsReadOnly();

    // Domain events
    private readonly List<IDomainEvent> _domainEvents = [];
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();

    private Course() { } // EF Core

    public static Course Create(
        string title,
        string slug,
        Guid examTrackId,
        string? subtitle = null,
        string? description = null,
        string? thumbnailUrl = null,
        DifficultyLevel level = DifficultyLevel.Beginner,
        decimal? pricePkr = null,
        decimal? priceUsd = null,
        Guid? instructorId = null,
        string? instructorName = null)
    {
        var course = new Course
        {
            Title = title,
            Slug = slug,
            ExamTrackId = examTrackId,
            Subtitle = subtitle,
            Description = description,
            ThumbnailUrl = thumbnailUrl,
            Level = level,
            PricePkr = pricePkr,
            PriceUsd = priceUsd,
            InstructorId = instructorId,
            InstructorName = instructorName
        };

        course._domainEvents.Add(new CatalogEvents.CourseCreated(course.Id, title));
        return course;
    }

    public void Update(
        string title,
        string slug,
        string? subtitle,
        string? description,
        string? thumbnailUrl,
        string? previewVideoUrl,
        DifficultyLevel level,
        decimal? pricePkr,
        decimal? priceUsd,
        Guid? instructorId,
        string? instructorName,
        bool isFeatured,
        int sortOrder)
    {
        Title = title;
        Slug = slug;
        Subtitle = subtitle;
        Description = description;
        ThumbnailUrl = thumbnailUrl;
        PreviewVideoUrl = previewVideoUrl;
        Level = level;
        PricePkr = pricePkr;
        PriceUsd = priceUsd;
        InstructorId = instructorId;
        InstructorName = instructorName;
        IsFeatured = isFeatured;
        SortOrder = sortOrder;
    }

    public void Publish()
    {
        if (Status == CourseStatus.Published) return;
        Status = CourseStatus.Published;
        PublishedAt = DateTimeOffset.UtcNow;
        _domainEvents.Add(new CatalogEvents.CoursePublished(Id, Title));
    }

    public void Unpublish()
    {
        Status = CourseStatus.Draft;
    }

    public void Archive()
    {
        Status = CourseStatus.Archived;
    }

    public void SetThumbnail(string url)
    {
        ThumbnailUrl = url;
    }

    /// <summary>
    /// Recalculates denormalized counters from child lectures.
    /// Call after adding/removing sections or lectures.
    /// </summary>
    public void RecalculateStats()
    {
        var lectures = _sections.SelectMany(s => s.Lectures).Where(l => l.IsPublished).ToList();
        LectureCount = lectures.Count;
        DurationMinutes = lectures.Sum(l => l.DurationMinutes);
    }

    public void AddSection(Section section)
    {
        _sections.Add(section);
    }

    public bool IsFree => PricePkr is null or 0 && PriceUsd is null or 0;
}

public enum CourseStatus
{
    Draft = 0,
    Published = 1,
    Archived = 2
}

public enum DifficultyLevel
{
    Beginner = 0,
    Intermediate = 1,
    Advanced = 2
}
