using System.Security.Claims;
using FAME.Infrastructure.Persistence;
using FAME.Modules.Enrollment.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Enrollment.Features.Enrollments;

// ── Enroll Student ──────────────────────────────────────────────

public sealed record EnrollStudentCommand(Guid StudentId, EnrollRequest Request)
    : IRequest<Result<EnrollmentDto>>;

internal sealed class EnrollStudentHandler(ApplicationDbContext db)
    : IRequestHandler<EnrollStudentCommand, Result<EnrollmentDto>>
{
    public async Task<Result<EnrollmentDto>> Handle(
        EnrollStudentCommand command, CancellationToken cancellationToken)
    {
        var plan = await db.Set<SubscriptionPlan>()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == command.Request.PlanId, cancellationToken);

        if (plan is null)
            return Result<EnrollmentDto>.Failure(Error.NotFound("SubscriptionPlan", command.Request.PlanId));

        if (!plan.IsActive)
            return Result<EnrollmentDto>.Failure(Error.Validation("This subscription plan is not currently available."));

        // Check for existing active enrollment to the same plan
        var existingActive = await db.Set<StudentEnrollment>()
            .AnyAsync(e =>
                e.StudentId == command.StudentId &&
                e.PlanId == command.Request.PlanId &&
                e.Status == EnrollmentStatus.Active &&
                (e.ExpiresAt == null || e.ExpiresAt > DateTimeOffset.UtcNow),
                cancellationToken);

        if (existingActive)
            return Result<EnrollmentDto>.Failure(
                Error.Conflict("Student already has an active subscription to this plan."));

        var enrollment = StudentEnrollment.Create(
            command.StudentId,
            plan.Id,
            plan.DurationDays,
            command.Request.AmountPaid,
            command.Request.Currency,
            command.Request.PaymentId);

        db.Set<StudentEnrollment>().Add(enrollment);
        await db.SaveChangesAsync(cancellationToken);

        return new EnrollmentDto(
            enrollment.Id, enrollment.StudentId, enrollment.PlanId, plan.Name,
            enrollment.StartDate, enrollment.ExpiresAt, enrollment.Status.ToString(),
            enrollment.AmountPaid, enrollment.Currency, enrollment.IsActiveNow);
    }
}

// ── List My Enrollments ─────────────────────────────────────────

public sealed record ListMyEnrollmentsQuery(Guid StudentId)
    : IRequest<IReadOnlyList<EnrollmentDto>>;

internal sealed class ListMyEnrollmentsHandler(ApplicationDbContext db)
    : IRequestHandler<ListMyEnrollmentsQuery, IReadOnlyList<EnrollmentDto>>
{
    public async Task<IReadOnlyList<EnrollmentDto>> Handle(
        ListMyEnrollmentsQuery request, CancellationToken cancellationToken)
    {
        return await db.Set<StudentEnrollment>()
            .AsNoTracking()
            .Include(e => e.Plan)
            .Where(e => e.StudentId == request.StudentId)
            .OrderByDescending(e => e.StartDate)
            .Select(e => new EnrollmentDto(
                e.Id, e.StudentId, e.PlanId, e.Plan.Name,
                e.StartDate, e.ExpiresAt, e.Status.ToString(),
                e.AmountPaid, e.Currency, e.IsActiveNow))
            .ToListAsync(cancellationToken);
    }
}

// ── Cancel Enrollment ───────────────────────────────────────────

public sealed record CancelEnrollmentCommand(Guid EnrollmentId, Guid StudentId, string? Reason = null)
    : IRequest<Result>;

internal sealed class CancelEnrollmentHandler(ApplicationDbContext db)
    : IRequestHandler<CancelEnrollmentCommand, Result>
{
    public async Task<Result> Handle(
        CancelEnrollmentCommand command, CancellationToken cancellationToken)
    {
        var enrollment = await db.Set<StudentEnrollment>()
            .FirstOrDefaultAsync(e => e.Id == command.EnrollmentId, cancellationToken);

        if (enrollment is null)
            return Result.Failure(Error.NotFound("StudentEnrollment", command.EnrollmentId));

        if (enrollment.StudentId != command.StudentId)
            return Result.Failure(Error.Forbidden());

        if (enrollment.Status != EnrollmentStatus.Active)
            return Result.Failure(Error.Validation("Only active enrollments can be cancelled."));

        enrollment.Cancel(command.Reason);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
