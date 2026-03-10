using FAME.SharedKernel.Domain;

namespace FAME.Modules.Payment.Domain;

public enum PaymentGateway
{
    Manual,
    JazzCash,
    Easypaisa,
    Stripe,
    BankTransfer
}

public enum OrderStatus
{
    Pending,
    Processing,
    Completed,
    Failed,
    Refunded,
    Cancelled
}

/// <summary>
/// Represents a payment order for a subscription plan.
/// </summary>
public class PaymentOrder : AuditableEntity
{
    public Guid StudentId { get; private set; }
    public Guid PlanId { get; private set; }
    public string OrderNumber { get; private set; } = string.Empty;
    public decimal AmountPkr { get; private set; }
    public decimal? AmountUsd { get; private set; }
    public string Currency { get; private set; } = "PKR";
    public PaymentGateway Gateway { get; private set; }
    public OrderStatus Status { get; private set; }
    public string? GatewayTransactionId { get; private set; }
    public string? GatewayResponse { get; private set; }
    public Guid? CouponId { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public DateTimeOffset? PaidAt { get; private set; }
    public string? FailureReason { get; private set; }
    public string? Notes { get; private set; }

    // Navigation
    public Coupon? Coupon { get; private set; }

    private PaymentOrder() { }

    public static PaymentOrder Create(
        Guid studentId,
        Guid planId,
        decimal amountPkr,
        string currency,
        PaymentGateway gateway,
        decimal? amountUsd = null,
        Guid? couponId = null,
        decimal discountAmount = 0)
    {
        return new PaymentOrder
        {
            StudentId = studentId,
            PlanId = planId,
            OrderNumber = GenerateOrderNumber(),
            AmountPkr = amountPkr,
            AmountUsd = amountUsd,
            Currency = currency,
            Gateway = gateway,
            Status = OrderStatus.Pending,
            CouponId = couponId,
            DiscountAmount = discountAmount
        };
    }

    public void MarkProcessing(string? gatewayTransactionId = null)
    {
        Status = OrderStatus.Processing;
        GatewayTransactionId = gatewayTransactionId;
    }

    public void MarkCompleted(string? gatewayTransactionId = null, string? gatewayResponse = null)
    {
        Status = OrderStatus.Completed;
        PaidAt = DateTimeOffset.UtcNow;
        if (gatewayTransactionId is not null) GatewayTransactionId = gatewayTransactionId;
        GatewayResponse = gatewayResponse;
    }

    public void MarkFailed(string reason, string? gatewayResponse = null)
    {
        Status = OrderStatus.Failed;
        FailureReason = reason;
        GatewayResponse = gatewayResponse;
    }

    public void MarkRefunded(string? notes = null)
    {
        Status = OrderStatus.Refunded;
        Notes = notes;
    }

    public void Cancel(string? reason = null)
    {
        Status = OrderStatus.Cancelled;
        Notes = reason;
    }

    public decimal FinalAmount => AmountPkr - DiscountAmount;

    private static string GenerateOrderNumber()
    {
        var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);
        var random = Random.Shared.Next(1000, 9999);
        return $"FAME-{timestamp}-{random}";
    }
}
