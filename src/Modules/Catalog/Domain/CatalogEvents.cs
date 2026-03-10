using FAME.SharedKernel.Domain;

namespace FAME.Modules.Catalog.Domain;

/// <summary>
/// Domain events raised by the Catalog module.
/// These are dispatched asynchronously after SaveChanges.
/// </summary>
public static class CatalogEvents
{
    /// <summary>Raised when a new course is created.</summary>
    public sealed record CourseCreated(Guid CourseId, string Title) : DomainEvent;

    /// <summary>Raised when a course transitions to Published status.</summary>
    public sealed record CoursePublished(Guid CourseId, string Title) : DomainEvent;

    /// <summary>Raised when a course is archived.</summary>
    public sealed record CourseArchived(Guid CourseId, string Title) : DomainEvent;

    /// <summary>Raised when a new exam track is created.</summary>
    public sealed record ExamTrackCreated(Guid ExamTrackId, string Name) : DomainEvent;

    /// <summary>Raised when a lecture video is processed and ready.</summary>
    public sealed record LectureVideoReady(Guid LectureId, string VideoUrl, int DurationMinutes) : DomainEvent;
}
