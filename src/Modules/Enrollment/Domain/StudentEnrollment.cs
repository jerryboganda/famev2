using FAME.SharedKernel.Domain;

namespace FAME.Modules.Enrollment.Domain;

/// <summary>
/// A student's active enrollment / subscription.
/// Tracks the subscription lifecycle: created → active → expired/cancelled.
/// </summary>
public sealed class StudentEnrollment : AuditableEntity, IHasDomainEvents
{
    /// <summary>FK to Identity.User (the student).</summary>
    public Guid StudentId { get; private set; }

    /// <summary>FK to SubscriptionPlan.</summary>
    public Guid PlanId { get; private set; }

    public SubscriptionPlan Plan { get; private set; } = null!;

    /// <summary>When the enrollment begins (access granted from this date).</summary>
    public DateTimeOffset StartDate { get; private set; }

    /// <summary>When the enrollment expires. Null = lifetime access.</summary>
    public DateTimeOffset? ExpiresAt { get; private set; }

    /// <summary>Current enrollment status.</summary>
    public EnrollmentStatus Status { get; private set; } = EnrollmentStatus.Active;

    /// <summary>When the enrollment was cancelled (if applicable).</summary>
    public DateTimeOffset? CancelledAt { get; private set; }

    /// <summary>Reason for cancellation.</summary>
    public string? CancellationReason { get; private set; }

    /// <summary>FK to Payment transaction (cross-module reference).</summary>
    public Guid? PaymentId { get; private set; }

    /// <summary>Amount paid.</summary>
    public decimal AmountPaid { get; private set; }

    /// <summary>Currency code (PKR or USD).</summary>
    public string Currency { get; private set; } = "PKR";

    // Domain events
    private readonly List<IDomainEvent> _domainEvents = [];
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();

    private StudentEnrollment() { } // EF Core

    public static StudentEnrollment Create(
        Guid studentId,
        Guid planId,
        int durationDays,
        decimal amountPaid,
        string currency = "PKR",
        Guid? paymentId = null)
    {
        var enrollment = new StudentEnrollment
        {
            StudentId = studentId,
            PlanId = planId,
            StartDate = DateTimeOffset.UtcNow,
            ExpiresAt = durationDays > 0 ? DateTimeOffset.UtcNow.AddDays(durationDays) : null,
            AmountPaid = amountPaid,
            Currency = currency,
            PaymentId = paymentId,
            Status = EnrollmentStatus.Active
        };

        enrollment._domainEvents.Add(new EnrollmentEvents.StudentEnrolled(
            enrollment.Id, studentId, planId));

        return enrollment;
    }

    /// <summary>Whether the enrollment is currently active and not expired.</summary>
    public bool IsActiveNow
    {
        get
        {
            if (Status != EnrollmentStatus.Active) return false;
            if (ExpiresAt.HasValue && DateTimeOffset.UtcNow > ExpiresAt.Value) return false;
            return true;
        }
    }

    public void Cancel(string? reason = null)
    {
        Status = EnrollmentStatus.Cancelled;
        CancelledAt = DateTimeOffset.UtcNow;
        CancellationReason = reason;
        _domainEvents.Add(new EnrollmentEvents.EnrollmentCancelled(Id, StudentId, PlanId, reason));
    }

    public void Expire()
    {
        Status = EnrollmentStatus.Expired;
        _domainEvents.Add(new EnrollmentEvents.EnrollmentExpired(Id, StudentId, PlanId));
    }

    public void Extend(int additionalDays)
    {
        var baseDate = ExpiresAt ?? DateTimeOffset.UtcNow;
        ExpiresAt = baseDate.AddDays(additionalDays);
        if (Status != EnrollmentStatus.Active)
            Status = EnrollmentStatus.Active;
    }
}

public enum EnrollmentStatus
{
    Active = 0,
    Expired = 1,
    Cancelled = 2,
    Suspended = 3
}
