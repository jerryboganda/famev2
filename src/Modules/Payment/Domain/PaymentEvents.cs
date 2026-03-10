using FAME.SharedKernel.Domain;

namespace FAME.Modules.Payment.Domain;

public sealed record PaymentCompleted(
    Guid OrderId,
    Guid StudentId,
    Guid PlanId,
    decimal Amount,
    string Currency,
    PaymentGateway Gateway) : DomainEvent;

public sealed record PaymentFailed(
    Guid OrderId,
    Guid StudentId,
    string Reason) : DomainEvent;

public sealed record PaymentRefunded(
    Guid OrderId,
    Guid StudentId,
    decimal Amount) : DomainEvent;

public sealed record CouponApplied(
    Guid OrderId,
    Guid CouponId,
    string CouponCode,
    decimal DiscountAmount) : DomainEvent;
