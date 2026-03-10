using FAME.SharedKernel.Domain;

namespace FAME.Modules.Assessment.Domain;

/// <summary>
/// A named collection of questions, typically aligned to an exam track or subject area.
/// E.g. "PLAB 1 - Anatomy", "FCPS Part 1 - Pharmacology".
/// </summary>
public sealed class QuestionBank : SoftDeletableEntity
{
    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    /// <summary>FK to Catalog.ExamTrack (cross-module reference by ID).</summary>
    public Guid? ExamTrackId { get; private set; }

    public bool IsActive { get; private set; } = true;

    public int SortOrder { get; private set; }

    // Navigation
    private readonly List<Question> _questions = [];
    public IReadOnlyCollection<Question> Questions => _questions.AsReadOnly();

    private QuestionBank() { } // EF Core

    public static QuestionBank Create(
        string name,
        string slug,
        string? description = null,
        Guid? examTrackId = null,
        int sortOrder = 0)
    {
        return new QuestionBank
        {
            Name = name,
            Slug = slug,
            Description = description,
            ExamTrackId = examTrackId,
            SortOrder = sortOrder
        };
    }

    public void Update(string name, string slug, string? description, Guid? examTrackId, int sortOrder)
    {
        Name = name;
        Slug = slug;
        Description = description;
        ExamTrackId = examTrackId;
        SortOrder = sortOrder;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
