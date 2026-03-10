using FAME.SharedKernel.Domain;

namespace FAME.Modules.Assessment.Domain;

/// <summary>
/// A student's answer to a single question within an exam attempt.
/// </summary>
public sealed class AttemptAnswer : Entity
{
    /// <summary>FK to ExamAttempt.</summary>
    public Guid ExamAttemptId { get; private set; }

    public ExamAttempt ExamAttempt { get; private set; } = null!;

    /// <summary>FK to Question.</summary>
    public Guid QuestionId { get; private set; }

    public Question Question { get; private set; } = null!;

    /// <summary>FK to QuestionOption (the option the student selected). Null = skipped.</summary>
    public Guid? SelectedOptionId { get; private set; }

    public QuestionOption? SelectedOption { get; private set; }

    /// <summary>Whether the selected option was correct.</summary>
    public bool IsCorrect { get; private set; }

    /// <summary>Time spent on this question in seconds.</summary>
    public int TimeSpentSeconds { get; private set; }

    /// <summary>Whether the student flagged/bookmarked this question for review.</summary>
    public bool IsFlagged { get; private set; }

    /// <summary>When the answer was recorded.</summary>
    public DateTimeOffset AnsweredAt { get; private set; }

    private AttemptAnswer() { } // EF Core

    internal static AttemptAnswer Create(
        Guid examAttemptId,
        Guid questionId,
        Guid? selectedOptionId,
        bool isCorrect,
        int timeSpentSeconds = 0)
    {
        return new AttemptAnswer
        {
            ExamAttemptId = examAttemptId,
            QuestionId = questionId,
            SelectedOptionId = selectedOptionId,
            IsCorrect = isCorrect,
            TimeSpentSeconds = timeSpentSeconds,
            AnsweredAt = DateTimeOffset.UtcNow
        };
    }

    internal void Update(Guid? selectedOptionId, bool isCorrect, int timeSpentSeconds)
    {
        SelectedOptionId = selectedOptionId;
        IsCorrect = isCorrect;
        TimeSpentSeconds = timeSpentSeconds;
        AnsweredAt = DateTimeOffset.UtcNow;
    }

    public void Flag() => IsFlagged = true;

    public void Unflag() => IsFlagged = false;
}
