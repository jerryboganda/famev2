using FAME.SharedKernel.Domain;

namespace FAME.Modules.Ambassador.Domain;

public enum ReferralCodeStatus
{
    Active,
    Disabled,
    Expired
}

public enum ConversionStatus
{
    Pending,
    Qualified,
    Paid,
    Rejected
}

public enum CommissionStatus
{
    Pending,
    Approved,
    Paid,
    Cancelled
}

/// <summary>
/// A unique referral code assigned to an ambassador.
/// </summary>
public sealed class ReferralCode : AuditableEntity
{
    public Guid AmbassadorUserId { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal CommissionPercentage { get; private set; }
    public decimal? DiscountPercentage { get; private set; }
    public ReferralCodeStatus Status { get; private set; }
    public DateTimeOffset? ExpiresAt { get; private set; }
    public int TotalClicks { get; private set; }
    public int TotalConversions { get; private set; }

    private ReferralCode() { }

    public static ReferralCode Create(Guid ambassadorUserId, string code,
        decimal commissionPercentage, string? description = null,
        decimal? discountPercentage = null, DateTimeOffset? expiresAt = null)
    {
        return new ReferralCode
        {
            AmbassadorUserId = ambassadorUserId,
            Code = code.ToUpperInvariant(),
            Description = description,
            CommissionPercentage = commissionPercentage,
            DiscountPercentage = discountPercentage,
            Status = ReferralCodeStatus.Active,
            ExpiresAt = expiresAt
        };
    }

    public void Disable() => Status = ReferralCodeStatus.Disabled;
    public void Activate() => Status = ReferralCodeStatus.Active;
    public void RecordClick() => TotalClicks++;
    public void RecordConversion() => TotalConversions++;

    public void Update(string? description, decimal commissionPercentage,
        decimal? discountPercentage, DateTimeOffset? expiresAt)
    {
        Description = description;
        CommissionPercentage = commissionPercentage;
        DiscountPercentage = discountPercentage;
        ExpiresAt = expiresAt;
    }
}

/// <summary>
/// Tracks when a referred user converts (e.g., completes a purchase).
/// </summary>
public sealed class ReferralConversion : Entity
{
    public Guid ReferralCodeId { get; private set; }
    public Guid ReferredUserId { get; private set; }
    public string? ReferredUserEmail { get; private set; }
    public decimal OrderAmount { get; private set; }
    public ConversionStatus Status { get; private set; }
    public DateTimeOffset ConvertedAt { get; private set; }
    public string? Notes { get; private set; }

    private ReferralConversion() { }

    public static ReferralConversion Create(Guid referralCodeId, Guid referredUserId,
        string? referredUserEmail, decimal orderAmount, string? notes = null)
    {
        return new ReferralConversion
        {
            ReferralCodeId = referralCodeId,
            ReferredUserId = referredUserId,
            ReferredUserEmail = referredUserEmail,
            OrderAmount = orderAmount,
            Status = ConversionStatus.Pending,
            ConvertedAt = DateTimeOffset.UtcNow,
            Notes = notes
        };
    }

    public void Qualify() => Status = ConversionStatus.Qualified;
    public void MarkPaid() => Status = ConversionStatus.Paid;
    public void Reject() => Status = ConversionStatus.Rejected;
}

/// <summary>
/// Commission earned by an ambassador for a conversion.
/// </summary>
public sealed class Commission : Entity
{
    public Guid AmbassadorUserId { get; private set; }
    public Guid ReferralConversionId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "USD";
    public CommissionStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? PaidAt { get; private set; }
    public string? PaymentReference { get; private set; }

    private Commission() { }

    public static Commission Create(Guid ambassadorUserId, Guid referralConversionId,
        decimal amount, string currency = "USD")
    {
        return new Commission
        {
            AmbassadorUserId = ambassadorUserId,
            ReferralConversionId = referralConversionId,
            Amount = amount,
            Currency = currency,
            Status = CommissionStatus.Pending,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void Approve() => Status = CommissionStatus.Approved;

    public void MarkPaid(string? paymentReference)
    {
        Status = CommissionStatus.Paid;
        PaidAt = DateTimeOffset.UtcNow;
        PaymentReference = paymentReference;
    }

    public void Cancel() => Status = CommissionStatus.Cancelled;
}
