using FAME.SharedKernel.Domain;

namespace FAME.Modules.Payment.Domain;

/// <summary>
/// Coupon / promo code for discounts.
/// </summary>
public class Coupon : SoftDeletableEntity
{
    public string Code { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public CouponType Type { get; private set; }
    public decimal Value { get; private set; }
    public decimal? MaxDiscountAmount { get; private set; }
    public int MaxUsages { get; private set; }
    public int CurrentUsages { get; private set; }
    public DateTimeOffset? ValidFrom { get; private set; }
    public DateTimeOffset? ValidUntil { get; private set; }
    public bool IsActive { get; private set; }
    public Guid? ExamTrackId { get; private set; }
    public Guid? PlanId { get; private set; }

    private Coupon() { }

    public static Coupon Create(
        string code,
        CouponType type,
        decimal value,
        int maxUsages = 0,
        string? description = null,
        decimal? maxDiscountAmount = null,
        DateTimeOffset? validFrom = null,
        DateTimeOffset? validUntil = null,
        Guid? examTrackId = null,
        Guid? planId = null)
    {
        return new Coupon
        {
            Code = code.ToUpperInvariant(),
            Type = type,
            Value = value,
            MaxUsages = maxUsages,
            Description = description,
            MaxDiscountAmount = maxDiscountAmount,
            ValidFrom = validFrom,
            ValidUntil = validUntil,
            ExamTrackId = examTrackId,
            PlanId = planId,
            IsActive = true
        };
    }

    public void Update(
        string code,
        CouponType type,
        decimal value,
        int maxUsages,
        string? description,
        decimal? maxDiscountAmount,
        DateTimeOffset? validFrom,
        DateTimeOffset? validUntil,
        Guid? examTrackId,
        Guid? planId)
    {
        Code = code.ToUpperInvariant();
        Type = type;
        Value = value;
        MaxUsages = maxUsages;
        Description = description;
        MaxDiscountAmount = maxDiscountAmount;
        ValidFrom = validFrom;
        ValidUntil = validUntil;
        ExamTrackId = examTrackId;
        PlanId = planId;
    }

    public bool IsValid
    {
        get
        {
            if (!IsActive) return false;
            if (MaxUsages > 0 && CurrentUsages >= MaxUsages) return false;
            var now = DateTimeOffset.UtcNow;
            if (ValidFrom.HasValue && now < ValidFrom.Value) return false;
            if (ValidUntil.HasValue && now > ValidUntil.Value) return false;
            return true;
        }
    }

    public decimal CalculateDiscount(decimal originalAmount)
    {
        if (!IsValid) return 0;

        var discount = Type switch
        {
            CouponType.Percentage => originalAmount * (Value / 100),
            CouponType.FixedAmount => Value,
            _ => 0
        };

        if (MaxDiscountAmount.HasValue && discount > MaxDiscountAmount.Value)
            discount = MaxDiscountAmount.Value;

        return Math.Min(discount, originalAmount);
    }

    public void IncrementUsage() => CurrentUsages++;
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}

public enum CouponType
{
    Percentage,
    FixedAmount
}
