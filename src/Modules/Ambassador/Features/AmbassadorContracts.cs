namespace FAME.Modules.Ambassador.Features;

// ── Referral Code DTOs ─────────────────────────────────────

public sealed record ReferralCodeDto(
    Guid Id, Guid AmbassadorUserId, string Code,
    string? Description, decimal CommissionPercentage,
    decimal? DiscountPercentage, string Status,
    DateTimeOffset? ExpiresAt, int TotalClicks,
    int TotalConversions, DateTimeOffset CreatedAt);

public sealed record CreateReferralCodeRequest(
    string Code, decimal CommissionPercentage,
    string? Description, decimal? DiscountPercentage,
    DateTimeOffset? ExpiresAt);

public sealed record UpdateReferralCodeRequest(
    string? Description, decimal CommissionPercentage,
    decimal? DiscountPercentage, DateTimeOffset? ExpiresAt);

// ── Conversion DTOs ────────────────────────────────────────

public sealed record ReferralConversionDto(
    Guid Id, Guid ReferralCodeId, Guid ReferredUserId,
    string? ReferredUserEmail, decimal OrderAmount,
    string Status, DateTimeOffset ConvertedAt, string? Notes);

public sealed record CreateConversionRequest(
    string ReferralCode, Guid ReferredUserId,
    string? ReferredUserEmail, decimal OrderAmount, string? Notes);

// ── Commission DTOs ────────────────────────────────────────

public sealed record CommissionDto(
    Guid Id, Guid AmbassadorUserId, Guid ReferralConversionId,
    decimal Amount, string Currency, string Status,
    DateTimeOffset CreatedAt, DateTimeOffset? PaidAt,
    string? PaymentReference);

public sealed record MarkCommissionPaidRequest(string? PaymentReference);

public sealed record MessageResponse(string Message);
