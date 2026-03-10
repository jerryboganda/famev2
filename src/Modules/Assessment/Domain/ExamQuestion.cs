using FAME.SharedKernel.Domain;

namespace FAME.Modules.Assessment.Domain;

/// <summary>
/// Join entity mapping a specific question to an exam with a fixed sort order.
/// This allows the same question to appear in multiple exams.
/// </summary>
public sealed class ExamQuestion : Entity
{
    /// <summary>FK to Exam.</summary>
    public Guid ExamId { get; private set; }

    public Exam Exam { get; private set; } = null!;

    /// <summary>FK to Question.</summary>
    public Guid QuestionId { get; private set; }

    public Question Question { get; private set; } = null!;

    /// <summary>Position of this question within the exam.</summary>
    public int SortOrder { get; private set; }

    private ExamQuestion() { } // EF Core

    public static ExamQuestion Create(Guid examId, Guid questionId, int sortOrder) => new()
    {
        ExamId = examId,
        QuestionId = questionId,
        SortOrder = sortOrder
    };
}
