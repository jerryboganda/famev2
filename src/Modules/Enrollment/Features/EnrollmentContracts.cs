namespace FAME.Modules.Enrollment.Features;

// ── Subscription Plan DTOs ─────────────────────────────────────

public sealed record SubscriptionPlanDto(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    decimal PricePkr,
    decimal? PriceUsd,
    int DurationDays,
    string Interval,
    Guid? ExamTrackId,
    bool IsAllAccess,
    bool IsActive,
    bool IsFeatured,
    int SortOrder,
    int? MaxStudents,
    string? FeaturesJson);

public sealed record CreatePlanRequest(
    string Name,
    string Slug,
    decimal PricePkr,
    int DurationDays,
    string Interval = "OneTime",
    string? Description = null,
    decimal? PriceUsd = null,
    Guid? ExamTrackId = null,
    bool IsAllAccess = false,
    int? MaxStudents = null,
    string? FeaturesJson = null);

public sealed record UpdatePlanRequest(
    string Name,
    string Slug,
    decimal PricePkr,
    int DurationDays,
    string Interval = "OneTime",
    string? Description = null,
    decimal? PriceUsd = null,
    Guid? ExamTrackId = null,
    bool IsAllAccess = false,
    int? MaxStudents = null,
    string? FeaturesJson = null);

// ── Enrollment DTOs ────────────────────────────────────────────

public sealed record EnrollmentDto(
    Guid Id,
    Guid StudentId,
    Guid PlanId,
    string PlanName,
    DateTimeOffset StartDate,
    DateTimeOffset? ExpiresAt,
    string Status,
    decimal AmountPaid,
    string Currency,
    bool IsActiveNow);

public sealed record EnrollRequest(
    Guid PlanId,
    decimal AmountPaid,
    string Currency = "PKR",
    Guid? PaymentId = null);

// ── Course Progress DTOs ───────────────────────────────────────

public sealed record CourseProgressDto(
    Guid Id,
    Guid StudentId,
    Guid CourseId,
    int TotalLectures,
    int CompletedLectures,
    decimal PercentComplete,
    DateTimeOffset LastAccessedAt,
    Guid? LastLectureId,
    int LastPositionSeconds,
    int TotalTimeSeconds,
    bool IsCompleted,
    DateTimeOffset? CompletedAt);

public sealed record UpdateProgressRequest(
    Guid CourseId,
    Guid? LectureId = null,
    int PositionSeconds = 0,
    int TimeSpent = 0);

public sealed record CompleteLectureRequest(
    Guid CourseId,
    Guid LectureId);

public sealed record MessageResponse(string Message);
