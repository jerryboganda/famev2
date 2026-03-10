namespace FAME.Modules.Catalog.Domain;

/// <summary>
/// The top-level exam category (e.g. "PLAB 1", "USMLE Step 1", "MRCP Part 1", "FCPS Part 1").
/// Students select an exam track which determines which courses are available.
/// </summary>
public sealed class ExamTrack : FAME.SharedKernel.Domain.SoftDeletableEntity
{
    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public string? IconUrl { get; private set; }

    public int SortOrder { get; private set; }

    public bool IsActive { get; private set; } = true;

    // Navigation
    private readonly List<Course> _courses = [];
    public IReadOnlyCollection<Course> Courses => _courses.AsReadOnly();

    private ExamTrack() { } // EF Core

    public static ExamTrack Create(
        string name,
        string slug,
        string? description = null,
        string? iconUrl = null,
        int sortOrder = 0)
    {
        return new ExamTrack
        {
            Name = name,
            Slug = slug,
            Description = description,
            IconUrl = iconUrl,
            SortOrder = sortOrder
        };
    }

    public void Update(string name, string slug, string? description, string? iconUrl, int sortOrder)
    {
        Name = name;
        Slug = slug;
        Description = description;
        IconUrl = iconUrl;
        SortOrder = sortOrder;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
