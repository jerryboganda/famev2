using FAME.SharedKernel.Domain;

namespace FAME.Modules.Enrollment.Domain;

/// <summary>
/// Domain events raised by Enrollment module entities.
/// </summary>
public static class EnrollmentEvents
{
    public sealed record StudentEnrolled(Guid EnrollmentId, Guid StudentId, Guid PlanId) : DomainEvent;

    public sealed record EnrollmentCancelled(Guid EnrollmentId, Guid StudentId, Guid PlanId, string? Reason) : DomainEvent;

    public sealed record EnrollmentExpired(Guid EnrollmentId, Guid StudentId, Guid PlanId) : DomainEvent;

    public sealed record CourseCompleted(Guid CourseProgressId, Guid StudentId, Guid CourseId) : DomainEvent;

    public sealed record LectureCompleted(Guid CourseProgressId, Guid StudentId, Guid LectureId) : DomainEvent;
}
