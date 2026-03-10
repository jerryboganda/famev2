using FAME.SharedKernel.Domain;

namespace FAME.Modules.Assessment.Domain;

/// <summary>
/// A single MCQ question with options, correct answer, and explanation.
/// Questions belong to a QuestionBank and can be tagged for filtering.
/// </summary>
public sealed class Question : SoftDeletableEntity
{
    /// <summary>The question text / stem (may contain HTML).</summary>
    public string Stem { get; private set; } = string.Empty;

    /// <summary>Optional rich-text explanation shown after answering.</summary>
    public string? Explanation { get; private set; }

    /// <summary>Optional image/diagram URL to accompany the stem.</summary>
    public string? ImageUrl { get; private set; }

    /// <summary>Difficulty level for adaptive learning.</summary>
    public DifficultyLevel Difficulty { get; private set; } = DifficultyLevel.Medium;

    /// <summary>Subject tag for filtering (e.g. "Anatomy", "Pharmacology").</summary>
    public string? Subject { get; private set; }

    /// <summary>Topic tag for finer-grained filtering (e.g. "Upper Limb", "ANS").</summary>
    public string? Topic { get; private set; }

    /// <summary>
    /// Year the question is associated with (e.g. past paper year).
    /// Null if not from a past paper.
    /// </summary>
    public int? Year { get; private set; }

    /// <summary>Whether this question is approved for use in exams.</summary>
    public bool IsApproved { get; private set; }

    /// <summary>Whether this question is currently active/usable.</summary>
    public bool IsActive { get; private set; } = true;

    public int SortOrder { get; private set; }

    /// <summary>FK to QuestionBank.</summary>
    public Guid QuestionBankId { get; private set; }

    public QuestionBank QuestionBank { get; private set; } = null!;

    // Navigation — Options (A, B, C, D, E…)
    private readonly List<QuestionOption> _options = [];
    public IReadOnlyCollection<QuestionOption> Options => _options.AsReadOnly();

    // Navigation — Tags
    private readonly List<QuestionTag> _questionTags = [];
    public IReadOnlyCollection<QuestionTag> QuestionTags => _questionTags.AsReadOnly();

    private Question() { } // EF Core

    public static Question Create(
        string stem,
        Guid questionBankId,
        string? explanation = null,
        string? imageUrl = null,
        DifficultyLevel difficulty = DifficultyLevel.Medium,
        string? subject = null,
        string? topic = null,
        int? year = null,
        int sortOrder = 0)
    {
        return new Question
        {
            Stem = stem,
            QuestionBankId = questionBankId,
            Explanation = explanation,
            ImageUrl = imageUrl,
            Difficulty = difficulty,
            Subject = subject,
            Topic = topic,
            Year = year,
            SortOrder = sortOrder
        };
    }

    public void Update(
        string stem,
        string? explanation,
        string? imageUrl,
        DifficultyLevel difficulty,
        string? subject,
        string? topic,
        int? year,
        int sortOrder)
    {
        Stem = stem;
        Explanation = explanation;
        ImageUrl = imageUrl;
        Difficulty = difficulty;
        Subject = subject;
        Topic = topic;
        Year = year;
        SortOrder = sortOrder;
    }

    public void Approve() => IsApproved = true;

    public void Reject() => IsApproved = false;

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    /// <summary>
    /// Adds an option to this question.
    /// </summary>
    public QuestionOption AddOption(string label, string text, bool isCorrect, string? explanation = null)
    {
        var option = QuestionOption.Create(Id, label, text, isCorrect, _options.Count, explanation);
        _options.Add(option);
        return option;
    }

    /// <summary>
    /// Replaces all options with a new set.
    /// </summary>
    public void SetOptions(IEnumerable<(string Label, string Text, bool IsCorrect, string? Explanation)> options)
    {
        _options.Clear();
        int sortOrder = 0;
        foreach (var (label, text, isCorrect, explanation) in options)
        {
            _options.Add(QuestionOption.Create(Id, label, text, isCorrect, sortOrder++, explanation));
        }
    }
}

/// <summary>Difficulty levels for questions.</summary>
public enum DifficultyLevel
{
    Easy = 0,
    Medium = 1,
    Hard = 2
}
