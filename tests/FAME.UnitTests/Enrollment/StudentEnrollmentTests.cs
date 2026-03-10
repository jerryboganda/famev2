using FAME.Modules.Enrollment.Domain;
using FluentAssertions;
using Xunit;

namespace FAME.UnitTests.Enrollment;

public sealed class StudentEnrollmentTests
{
    [Fact]
    public void Create_Should_Set_Active_Status()
    {
        var studentId = Guid.CreateVersion7();
        var planId = Guid.CreateVersion7();

        var enrollment = StudentEnrollment.Create(studentId, planId, 30, 3999m);

        enrollment.StudentId.Should().Be(studentId);
        enrollment.PlanId.Should().Be(planId);
        enrollment.Status.Should().Be(EnrollmentStatus.Active);
        enrollment.AmountPaid.Should().Be(3999m);
        enrollment.Currency.Should().Be("PKR");
        enrollment.StartDate.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
        enrollment.ExpiresAt.Should().NotBeNull();
    }

    [Fact]
    public void Create_Should_Raise_StudentEnrolled_Event()
    {
        var enrollment = StudentEnrollment.Create(
            Guid.CreateVersion7(), Guid.CreateVersion7(), 30, 1000m);

        enrollment.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<EnrollmentEvents.StudentEnrolled>();
    }

    [Fact]
    public void Create_Lifetime_Should_Have_No_Expiry()
    {
        var enrollment = StudentEnrollment.Create(
            Guid.CreateVersion7(), Guid.CreateVersion7(), 0, 49999m);

        enrollment.ExpiresAt.Should().BeNull();
    }

    [Fact]
    public void IsActiveNow_Should_Be_True_For_Active_NonExpired()
    {
        var enrollment = StudentEnrollment.Create(
            Guid.CreateVersion7(), Guid.CreateVersion7(), 30, 1000m);

        enrollment.IsActiveNow.Should().BeTrue();
    }

    [Fact]
    public void Cancel_Should_Set_Cancelled_Status()
    {
        var enrollment = StudentEnrollment.Create(
            Guid.CreateVersion7(), Guid.CreateVersion7(), 30, 1000m);

        enrollment.Cancel("Changed mind");

        enrollment.Status.Should().Be(EnrollmentStatus.Cancelled);
        enrollment.CancelledAt.Should().NotBeNull();
        enrollment.CancellationReason.Should().Be("Changed mind");
        enrollment.IsActiveNow.Should().BeFalse();
    }

    [Fact]
    public void Cancel_Should_Raise_EnrollmentCancelled_Event()
    {
        var enrollment = StudentEnrollment.Create(
            Guid.CreateVersion7(), Guid.CreateVersion7(), 30, 1000m);

        enrollment.Cancel();

        enrollment.DomainEvents.Should().HaveCount(2); // Enrolled + Cancelled
    }

    [Fact]
    public void Expire_Should_Set_Expired_Status()
    {
        var enrollment = StudentEnrollment.Create(
            Guid.CreateVersion7(), Guid.CreateVersion7(), 30, 1000m);

        enrollment.Expire();

        enrollment.Status.Should().Be(EnrollmentStatus.Expired);
        enrollment.IsActiveNow.Should().BeFalse();
    }

    [Fact]
    public void Extend_Should_Push_Expiry_Forward()
    {
        var enrollment = StudentEnrollment.Create(
            Guid.CreateVersion7(), Guid.CreateVersion7(), 30, 1000m);
        var originalExpiry = enrollment.ExpiresAt!.Value;

        enrollment.Extend(15);

        enrollment.ExpiresAt.Should().BeCloseTo(
            originalExpiry.AddDays(15), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Extend_Expired_Enrollment_Should_Reactivate()
    {
        var enrollment = StudentEnrollment.Create(
            Guid.CreateVersion7(), Guid.CreateVersion7(), 30, 1000m);
        enrollment.Expire();

        enrollment.Extend(30);

        enrollment.Status.Should().Be(EnrollmentStatus.Active);
    }

    [Fact]
    public void Create_With_Usd_Should_Set_Currency()
    {
        var enrollment = StudentEnrollment.Create(
            Guid.CreateVersion7(), Guid.CreateVersion7(), 365, 99.99m, "USD");

        enrollment.Currency.Should().Be("USD");
        enrollment.AmountPaid.Should().Be(99.99m);
    }
}
