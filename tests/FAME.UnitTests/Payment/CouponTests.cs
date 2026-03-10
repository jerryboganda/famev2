using FAME.Modules.Payment.Domain;
using FluentAssertions;
using Xunit;

namespace FAME.UnitTests.Payment;

public sealed class CouponTests
{
    [Fact]
    public void Create_Should_Set_Properties()
    {
        var coupon = Coupon.Create("WELCOME20", CouponType.Percentage, 20m, 1000,
            description: "20% off");

        coupon.Code.Should().Be("WELCOME20");
        coupon.Type.Should().Be(CouponType.Percentage);
        coupon.Value.Should().Be(20m);
        coupon.MaxUsages.Should().Be(1000);
        coupon.CurrentUsages.Should().Be(0);
        coupon.IsActive.Should().BeTrue();
        coupon.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Code_Should_Be_Uppercased()
    {
        var coupon = Coupon.Create("lowercase", CouponType.Percentage, 10m);

        coupon.Code.Should().Be("LOWERCASE");
    }

    // ── IsValid Tests ──────────────────────────────────────────

    [Fact]
    public void IsValid_Should_Be_False_When_Deactivated()
    {
        var coupon = Coupon.Create("TEST", CouponType.Percentage, 10m);

        coupon.Deactivate();

        coupon.IsValid.Should().BeFalse();
    }

    [Fact]
    public void IsValid_Should_Be_False_When_MaxUsages_Reached()
    {
        var coupon = Coupon.Create("TEST", CouponType.Percentage, 10m, maxUsages: 1);

        coupon.IncrementUsage();

        coupon.IsValid.Should().BeFalse();
    }

    [Fact]
    public void IsValid_Should_Be_False_When_Expired()
    {
        var coupon = Coupon.Create("TEST", CouponType.Percentage, 10m,
            validUntil: DateTimeOffset.UtcNow.AddDays(-1));

        coupon.IsValid.Should().BeFalse();
    }

    [Fact]
    public void IsValid_Should_Be_False_When_Not_Yet_Active()
    {
        var coupon = Coupon.Create("TEST", CouponType.Percentage, 10m,
            validFrom: DateTimeOffset.UtcNow.AddDays(1));

        coupon.IsValid.Should().BeFalse();
    }

    [Fact]
    public void IsValid_Should_Be_True_When_Within_Date_Range()
    {
        var coupon = Coupon.Create("TEST", CouponType.Percentage, 10m,
            validFrom: DateTimeOffset.UtcNow.AddDays(-1),
            validUntil: DateTimeOffset.UtcNow.AddDays(1));

        coupon.IsValid.Should().BeTrue();
    }

    // ── CalculateDiscount Tests ────────────────────────────────

    [Fact]
    public void CalculateDiscount_Percentage_Should_Return_Correct_Amount()
    {
        var coupon = Coupon.Create("PCT20", CouponType.Percentage, 20m);

        var discount = coupon.CalculateDiscount(1000m);

        discount.Should().Be(200m);
    }

    [Fact]
    public void CalculateDiscount_FixedAmount_Should_Return_Value()
    {
        var coupon = Coupon.Create("FLAT500", CouponType.FixedAmount, 500m);

        var discount = coupon.CalculateDiscount(3000m);

        discount.Should().Be(500m);
    }

    [Fact]
    public void CalculateDiscount_FixedAmount_Should_Not_Exceed_Original()
    {
        var coupon = Coupon.Create("BIG", CouponType.FixedAmount, 5000m);

        var discount = coupon.CalculateDiscount(1000m);

        discount.Should().Be(1000m); // capped at original amount
    }

    [Fact]
    public void CalculateDiscount_With_MaxDiscount_Should_Cap()
    {
        var coupon = Coupon.Create("PCT50", CouponType.Percentage, 50m,
            maxDiscountAmount: 500m);

        var discount = coupon.CalculateDiscount(5000m);

        // 50% of 5000 = 2500, but capped at 500
        discount.Should().Be(500m);
    }

    [Fact]
    public void CalculateDiscount_Invalid_Coupon_Should_Return_Zero()
    {
        var coupon = Coupon.Create("EXPIRED", CouponType.Percentage, 20m,
            validUntil: DateTimeOffset.UtcNow.AddDays(-1));

        var discount = coupon.CalculateDiscount(1000m);

        discount.Should().Be(0m);
    }

    [Fact]
    public void CalculateDiscount_100_Percent_Should_Return_Full_Amount()
    {
        var coupon = Coupon.Create("FREE", CouponType.Percentage, 100m);

        var discount = coupon.CalculateDiscount(2999m);

        discount.Should().Be(2999m);
    }

    // ── IncrementUsage Tests ───────────────────────────────────

    [Fact]
    public void IncrementUsage_Should_Increase_CurrentUsages()
    {
        var coupon = Coupon.Create("TEST", CouponType.Percentage, 10m, maxUsages: 5);

        coupon.IncrementUsage();
        coupon.IncrementUsage();

        coupon.CurrentUsages.Should().Be(2);
        coupon.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Activate_After_Deactivate_Should_Restore()
    {
        var coupon = Coupon.Create("TEST", CouponType.Percentage, 10m);
        coupon.Deactivate();

        coupon.Activate();

        coupon.IsActive.Should().BeTrue();
        coupon.IsValid.Should().BeTrue();
    }
}
