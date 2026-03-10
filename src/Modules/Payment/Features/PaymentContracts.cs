namespace FAME.Modules.Payment.Features;

// ── Payment Order DTOs ──────────────────────────────────────

public sealed record PaymentOrderDto(
    Guid Id,
    Guid StudentId,
    Guid PlanId,
    string OrderNumber,
    decimal AmountPkr,
    decimal? AmountUsd,
    string Currency,
    string Gateway,
    string Status,
    string? GatewayTransactionId,
    Guid? CouponId,
    decimal DiscountAmount,
    decimal FinalAmount,
    DateTimeOffset? PaidAt,
    string? FailureReason,
    string? Notes,
    DateTimeOffset CreatedAt);

public sealed record CreateOrderRequest(
    Guid PlanId,
    string Gateway,
    string Currency = "PKR",
    string? CouponCode = null);

public sealed record ConfirmPaymentRequest(
    string? GatewayTransactionId = null,
    string? GatewayResponse = null);

public sealed record InitiatePaymentRequest(
    string? ReturnUrl = null);

// ── Coupon DTOs ─────────────────────────────────────────────

public sealed record CouponDto(
    Guid Id,
    string Code,
    string? Description,
    string Type,
    decimal Value,
    decimal? MaxDiscountAmount,
    int MaxUsages,
    int CurrentUsages,
    DateTimeOffset? ValidFrom,
    DateTimeOffset? ValidUntil,
    bool IsActive,
    bool IsValid,
    Guid? ExamTrackId,
    Guid? PlanId);

public sealed record CreateCouponRequest(
    string Code,
    string Type,
    decimal Value,
    int MaxUsages = 0,
    string? Description = null,
    decimal? MaxDiscountAmount = null,
    DateTimeOffset? ValidFrom = null,
    DateTimeOffset? ValidUntil = null,
    Guid? ExamTrackId = null,
    Guid? PlanId = null);

public sealed record UpdateCouponRequest(
    string Code,
    string Type,
    decimal Value,
    int MaxUsages = 0,
    string? Description = null,
    decimal? MaxDiscountAmount = null,
    DateTimeOffset? ValidFrom = null,
    DateTimeOffset? ValidUntil = null,
    Guid? ExamTrackId = null,
    Guid? PlanId = null);

public sealed record ValidateCouponRequest(
    string Code,
    decimal OriginalAmount);

public sealed record CouponValidationResult(
    bool IsValid,
    string? Code,
    decimal DiscountAmount,
    decimal FinalAmount,
    string? Message);

public sealed record MessageResponse(string Message);
