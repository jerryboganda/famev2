namespace FAME.SharedKernel.Domain;

/// <summary>
/// Represents a monetary value with currency. Prevents floating-point errors.
/// Uses decimal(18,2) precision matching the database column type.
/// </summary>
public sealed record Money
{
    public decimal Amount { get; }

    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);

        Amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        Currency = currency.ToUpperInvariant();
    }

    /// <summary>PKR zero amount.</summary>
    public static Money Zero(string currency = "PKR") => new(0, currency);

    public static Money Pkr(decimal amount) => new(amount, "PKR");

    public static Money Usd(decimal amount) => new(amount, "USD");

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount - other.Amount, Currency);
    }

    public Money ApplyDiscount(decimal percentage)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(percentage);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(percentage, 100);

        var discount = Amount * (percentage / 100m);
        return new Money(Amount - discount, Currency);
    }

    private void EnsureSameCurrency(Money other)
    {
        if (Currency != other.Currency)
        {
            throw new InvalidOperationException(
                $"Cannot operate on different currencies: {Currency} and {other.Currency}.");
        }
    }

    public override string ToString() => $"{Currency} {Amount:N2}";
}

/// <summary>
/// Represents a date range with inclusive start and exclusive end.
/// </summary>
public sealed record DateRange
{
    public DateTimeOffset Start { get; }

    public DateTimeOffset End { get; }

    public DateRange(DateTimeOffset start, DateTimeOffset end)
    {
        if (end <= start)
        {
            throw new ArgumentException("End date must be after start date.");
        }

        Start = start;
        End = end;
    }

    public bool Contains(DateTimeOffset date) => date >= Start && date < End;

    public bool IsActive() => Contains(DateTimeOffset.UtcNow);

    public TimeSpan Duration => End - Start;
}

/// <summary>
/// URL-friendly slug value object. Used for SEO-friendly URLs.
/// </summary>
public sealed record Slug
{
    public string Value { get; }

    public Slug(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = Slugify(value);
    }

    public static Slug FromTitle(string title) => new(title);

    public override string ToString() => Value;

    public static implicit operator string(Slug slug) => slug.Value;

    private static string Slugify(string input)
    {
        var slug = input.ToLowerInvariant().Trim();

        // Replace non-alphanumeric with hyphens
        slug = System.Text.RegularExpressions.Regex.Replace(slug, @"[^a-z0-9\s-]", "");
        slug = System.Text.RegularExpressions.Regex.Replace(slug, @"[\s-]+", "-");
        slug = slug.Trim('-');

        return slug;
    }
}
