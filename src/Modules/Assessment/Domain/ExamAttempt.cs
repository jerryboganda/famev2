using FAME.SharedKernel.Domain;

namespace FAME.Modules.Assessment.Domain;

/// <summary>
/// A student's attempt at taking an exam.
/// Tracks timing, score, and per-question answers.
/// </summary>
public sealed class ExamAttempt : AuditableEntity
{
    /// <summary>FK to Exam.</summary>
    public Guid ExamId { get; private set; }

    public Exam Exam { get; private set; } = null!;

    /// <summary>FK to Identity.User (the student).</summary>
    public Guid StudentId { get; private set; }

    /// <summary>When the attempt was started.</summary>
    public DateTimeOffset StartedAt { get; private set; }

    /// <summary>When the attempt was submitted. Null if still in progress.</summary>
    public DateTimeOffset? SubmittedAt { get; private set; }

    /// <summary>Total time spent in seconds.</summary>
    public int? TimeSpentSeconds { get; private set; }

    /// <summary>Number of correct answers.</summary>
    public int CorrectCount { get; private set; }

    /// <summary>Number of incorrect answers.</summary>
    public int IncorrectCount { get; private set; }

    /// <summary>Number of unanswered/skipped questions.</summary>
    public int SkippedCount { get; private set; }

    /// <summary>Total number of questions in this attempt.</summary>
    public int TotalQuestions { get; private set; }

    /// <summary>Calculated score percentage (0-100).</summary>
    public decimal ScorePercentage { get; private set; }

    /// <summary>Whether the student passed (based on exam's passing percentage).</summary>
    public bool? Passed { get; private set; }

    /// <summary>Current status of the attempt.</summary>
    public AttemptStatus Status { get; private set; } = AttemptStatus.InProgress;

    /// <summary>Attempt number (1st, 2nd, 3rd attempt for this student + exam).</summary>
    public int AttemptNumber { get; private set; } = 1;

    // Navigation — individual question answers
    private readonly List<AttemptAnswer> _answers = [];
    public IReadOnlyCollection<AttemptAnswer> Answers => _answers.AsReadOnly();

    private ExamAttempt() { } // EF Core

    public static ExamAttempt Start(Guid examId, Guid studentId, int totalQuestions, int attemptNumber = 1)
    {
        return new ExamAttempt
        {
            ExamId = examId,
            StudentId = studentId,
            TotalQuestions = totalQuestions,
            AttemptNumber = attemptNumber,
            StartedAt = DateTimeOffset.UtcNow,
            Status = AttemptStatus.InProgress
        };
    }

    /// <summary>
    /// Records an answer to a question within this attempt.
    /// </summary>
    public AttemptAnswer RecordAnswer(Guid questionId, Guid? selectedOptionId, bool isCorrect, int timeSpentSeconds = 0)
    {
        var existing = _answers.FirstOrDefault(a => a.QuestionId == questionId);
        if (existing is not null)
        {
            existing.Update(selectedOptionId, isCorrect, timeSpentSeconds);
            return existing;
        }

        var answer = AttemptAnswer.Create(Id, questionId, selectedOptionId, isCorrect, timeSpentSeconds);
        _answers.Add(answer);
        return answer;
    }

    /// <summary>
    /// Submits the attempt, calculating final score.
    /// </summary>
    public void Submit(int? passingPercentage)
    {
        SubmittedAt = DateTimeOffset.UtcNow;
        TimeSpentSeconds = (int)(SubmittedAt.Value - StartedAt).TotalSeconds;
        Status = AttemptStatus.Submitted;

        CorrectCount = _answers.Count(a => a.IsCorrect);
        IncorrectCount = _answers.Count(a => !a.IsCorrect && a.SelectedOptionId.HasValue);
        SkippedCount = TotalQuestions - _answers.Count(a => a.SelectedOptionId.HasValue);

        ScorePercentage = TotalQuestions > 0
            ? Math.Round((decimal)CorrectCount / TotalQuestions * 100, 2)
            : 0;

        if (passingPercentage.HasValue)
        {
            Passed = ScorePercentage >= passingPercentage.Value;
        }
    }

    /// <summary>Auto-submit when time expires.</summary>
    public void AutoSubmit(int? passingPercentage)
    {
        Submit(passingPercentage);
        Status = AttemptStatus.TimedOut;
    }

    /// <summary>Mark as abandoned (student left without submitting).</summary>
    public void Abandon()
    {
        Status = AttemptStatus.Abandoned;
        SubmittedAt = DateTimeOffset.UtcNow;
        TimeSpentSeconds = (int)(SubmittedAt.Value - StartedAt).TotalSeconds;
    }
}

public enum AttemptStatus
{
    InProgress = 0,
    Submitted = 1,
    TimedOut = 2,
    Abandoned = 3
}
