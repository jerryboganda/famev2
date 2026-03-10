using FAME.SharedKernel.Domain;

namespace FAME.Modules.Enrollment.Domain;

/// <summary>
/// A subscription plan (e.g. "Monthly PLAB 1", "Yearly All Access").
/// Plans define pricing, duration, and what content they grant access to.
/// </summary>
public sealed class SubscriptionPlan : SoftDeletableEntity
{
    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    /// <summary>Price in PKR.</summary>
    public decimal PricePkr { get; private set; }

    /// <summary>Price in USD (for international students).</summary>
    public decimal? PriceUsd { get; private set; }

    /// <summary>Duration in days. 0 = lifetime.</summary>
    public int DurationDays { get; private set; }

    /// <summary>Billing interval.</summary>
    public BillingInterval Interval { get; private set; } = BillingInterval.OneTime;

    /// <summary>Optional FK to Catalog.ExamTrack — plan grants access to this track.</summary>
    public Guid? ExamTrackId { get; private set; }

    /// <summary>Whether this plan grants access to all content.</summary>
    public bool IsAllAccess { get; private set; }

    public bool IsActive { get; private set; } = true;

    public bool IsFeatured { get; private set; }

    public int SortOrder { get; private set; }

    /// <summary>Maximum number of students (null = unlimited).</summary>
    public int? MaxStudents { get; private set; }

    /// <summary>Features included (stored as JSON for flexibility).</summary>
    public string? FeaturesJson { get; private set; }

    private SubscriptionPlan() { } // EF Core

    public static SubscriptionPlan Create(
        string name,
        string slug,
        decimal pricePkr,
        int durationDays,
        BillingInterval interval = BillingInterval.OneTime,
        string? description = null,
        decimal? priceUsd = null,
        Guid? examTrackId = null,
        bool isAllAccess = false,
        int? maxStudents = null,
        string? featuresJson = null)
    {
        return new SubscriptionPlan
        {
            Name = name,
            Slug = slug,
            PricePkr = pricePkr,
            DurationDays = durationDays,
            Interval = interval,
            Description = description,
            PriceUsd = priceUsd,
            ExamTrackId = examTrackId,
            IsAllAccess = isAllAccess,
            MaxStudents = maxStudents,
            FeaturesJson = featuresJson
        };
    }

    public void Update(
        string name,
        string slug,
        decimal pricePkr,
        int durationDays,
        BillingInterval interval,
        string? description,
        decimal? priceUsd,
        Guid? examTrackId,
        bool isAllAccess,
        int? maxStudents,
        string? featuresJson)
    {
        Name = name;
        Slug = slug;
        PricePkr = pricePkr;
        DurationDays = durationDays;
        Interval = interval;
        Description = description;
        PriceUsd = priceUsd;
        ExamTrackId = examTrackId;
        IsAllAccess = isAllAccess;
        MaxStudents = maxStudents;
        FeaturesJson = featuresJson;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    public void SetFeatured(bool featured) => IsFeatured = featured;
}

public enum BillingInterval
{
    OneTime = 0,
    Monthly = 1,
    Quarterly = 2,
    Yearly = 3
}
