using FAME.SharedKernel.Domain;

namespace FAME.Modules.Assessment.Domain;

/// <summary>
/// Domain events raised by Assessment module entities.
/// </summary>
public static class AssessmentEvents
{
    public sealed record ExamCreated(Guid ExamId, string Title) : DomainEvent;

    public sealed record ExamPublished(Guid ExamId, string Title) : DomainEvent;

    public sealed record ExamArchived(Guid ExamId, string Title) : DomainEvent;

    /// <summary>Raised when a student starts an exam attempt.</summary>
    public sealed record ExamAttemptStarted(Guid AttemptId, Guid ExamId, Guid StudentId) : DomainEvent;

    /// <summary>Raised when a student submits an exam attempt.</summary>
    public sealed record ExamAttemptSubmitted(
        Guid AttemptId,
        Guid ExamId,
        Guid StudentId,
        decimal ScorePercentage,
        bool? Passed) : DomainEvent;
}
