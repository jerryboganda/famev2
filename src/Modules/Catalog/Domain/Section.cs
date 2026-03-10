using FAME.SharedKernel.Domain;

namespace FAME.Modules.Catalog.Domain;

/// <summary>
/// A grouping of lectures within a course (e.g. "Week 1 — Cardiovascular System").
/// Sections are ordered within a course.
/// </summary>
public sealed class Section : AuditableEntity
{
    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public int SortOrder { get; private set; }

    public bool IsPublished { get; private set; } = true;

    /// <summary>Foreign key to Course.</summary>
    public Guid CourseId { get; private set; }

    public Course Course { get; private set; } = null!;

    // Navigation — Lectures
    private readonly List<Lecture> _lectures = [];
    public IReadOnlyCollection<Lecture> Lectures => _lectures.AsReadOnly();

    private Section() { } // EF Core

    public static Section Create(
        string title,
        Guid courseId,
        string? description = null,
        int sortOrder = 0)
    {
        return new Section
        {
            Title = title,
            CourseId = courseId,
            Description = description,
            SortOrder = sortOrder
        };
    }

    public void Update(string title, string? description, int sortOrder, bool isPublished)
    {
        Title = title;
        Description = description;
        SortOrder = sortOrder;
        IsPublished = isPublished;
    }

    public void AddLecture(Lecture lecture)
    {
        _lectures.Add(lecture);
    }
}
