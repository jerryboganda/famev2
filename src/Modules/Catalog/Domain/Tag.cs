using FAME.SharedKernel.Domain;

namespace FAME.Modules.Catalog.Domain;

/// <summary>
/// A label/category that can be applied to courses for filtering and search
/// (e.g. "Cardiovascular", "Pharmacology", "Surgery", "Most Popular").
/// </summary>
public sealed class Tag : Entity
{
    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string? ColorHex { get; private set; }

    private Tag() { } // EF Core

    public static Tag Create(string name, string slug, string? colorHex = null)
    {
        return new Tag
        {
            Name = name,
            Slug = slug,
            ColorHex = colorHex
        };
    }

    public void Update(string name, string slug, string? colorHex)
    {
        Name = name;
        Slug = slug;
        ColorHex = colorHex;
    }
}

/// <summary>
/// Join entity for the many-to-many relationship between Course and Tag.
/// </summary>
public sealed class CourseTag
{
    public Guid CourseId { get; private set; }

    public Course Course { get; private set; } = null!;

    public Guid TagId { get; private set; }

    public Tag Tag { get; private set; } = null!;

    private CourseTag() { } // EF Core

    public static CourseTag Create(Guid courseId, Guid tagId) =>
        new() { CourseId = courseId, TagId = tagId };
}
