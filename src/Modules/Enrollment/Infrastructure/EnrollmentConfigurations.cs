using FAME.Modules.Enrollment.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FAME.Modules.Enrollment.Infrastructure;

// ── SubscriptionPlan ───────────────────────────────────────────

internal sealed class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
{
    public void Configure(EntityTypeBuilder<SubscriptionPlan> builder)
    {
        builder.ToTable("subscription_plans");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Slug).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(2000);
        builder.Property(p => p.PricePkr).HasPrecision(10, 2);
        builder.Property(p => p.PriceUsd).HasPrecision(10, 2);
        builder.Property(p => p.Interval)
            .HasConversion<string>()
            .HasMaxLength(20);
        builder.Property(p => p.FeaturesJson).HasColumnType("jsonb");

        builder.HasIndex(p => p.Slug).IsUnique();
    }
}

// ── StudentEnrollment ──────────────────────────────────────────

internal sealed class StudentEnrollmentConfiguration : IEntityTypeConfiguration<StudentEnrollment>
{
    public void Configure(EntityTypeBuilder<StudentEnrollment> builder)
    {
        builder.ToTable("student_enrollments");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.AmountPaid).HasPrecision(10, 2);
        builder.Property(e => e.Currency).HasMaxLength(3);
        builder.Property(e => e.CancellationReason).HasMaxLength(1000);
        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasIndex(e => e.StudentId);
        builder.HasIndex(e => new { e.StudentId, e.PlanId });
        builder.HasIndex(e => e.Status);

        builder.HasOne(e => e.Plan)
            .WithMany()
            .HasForeignKey(e => e.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(e => e.DomainEvents);
    }
}

// ── CourseProgress ─────────────────────────────────────────────

internal sealed class CourseProgressConfiguration : IEntityTypeConfiguration<CourseProgress>
{
    public void Configure(EntityTypeBuilder<CourseProgress> builder)
    {
        builder.ToTable("course_progress");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.PercentComplete).HasPrecision(5, 2);

        builder.HasIndex(p => new { p.StudentId, p.CourseId }).IsUnique();
        builder.HasIndex(p => p.StudentId);

        builder.HasMany(p => p.LectureProgress)
            .WithOne(lp => lp.CourseProgress)
            .HasForeignKey(lp => lp.CourseProgressId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

// ── LectureProgress ────────────────────────────────────────────

internal sealed class LectureProgressConfiguration : IEntityTypeConfiguration<LectureProgress>
{
    public void Configure(EntityTypeBuilder<LectureProgress> builder)
    {
        builder.ToTable("lecture_progress");

        builder.HasKey(p => p.Id);

        builder.HasIndex(p => new { p.CourseProgressId, p.LectureId }).IsUnique();
    }
}
