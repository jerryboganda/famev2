using FAME.SharedKernel.Domain;

namespace FAME.Modules.Assessment.Domain;

/// <summary>
/// A single option (answer choice) for a question.
/// Typically A, B, C, D, E for MCQs.
/// </summary>
public sealed class QuestionOption : Entity
{
    /// <summary>Option label: A, B, C, D, E.</summary>
    public string Label { get; private set; } = string.Empty;

    /// <summary>Option text content.</summary>
    public string Text { get; private set; } = string.Empty;

    /// <summary>Whether this is the correct answer.</summary>
    public bool IsCorrect { get; private set; }

    /// <summary>Optional explanation specific to this option (why it's right or wrong).</summary>
    public string? Explanation { get; private set; }

    public int SortOrder { get; private set; }

    /// <summary>FK to Question.</summary>
    public Guid QuestionId { get; private set; }

    public Question Question { get; private set; } = null!;

    private QuestionOption() { } // EF Core

    internal static QuestionOption Create(
        Guid questionId,
        string label,
        string text,
        bool isCorrect,
        int sortOrder,
        string? explanation = null)
    {
        return new QuestionOption
        {
            QuestionId = questionId,
            Label = label,
            Text = text,
            IsCorrect = isCorrect,
            SortOrder = sortOrder,
            Explanation = explanation
        };
    }

    public void Update(string label, string text, bool isCorrect, string? explanation, int sortOrder)
    {
        Label = label;
        Text = text;
        IsCorrect = isCorrect;
        Explanation = explanation;
        SortOrder = sortOrder;
    }
}
