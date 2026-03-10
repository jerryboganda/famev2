namespace FAME.Modules.Assessment.Domain;

/// <summary>
/// Join entity for many-to-many Question ↔ Tag relationship.
/// Uses tag name directly (denormalized) for simplicity since assessment tags
/// are separate from catalog tags.
/// </summary>
public sealed class QuestionTag
{
    public Guid QuestionId { get; private set; }

    public Question Question { get; private set; } = null!;

    /// <summary>Tag name (e.g. "High-Yield", "Repeat", "Clinical").</summary>
    public string Tag { get; private set; } = string.Empty;

    private QuestionTag() { } // EF Core

    public static QuestionTag Create(Guid questionId, string tag) => new()
    {
        QuestionId = questionId,
        Tag = tag
    };
}
