using FAME.SharedKernel.Domain;
using FluentAssertions;
using Xunit;

namespace FAME.UnitTests.SharedKernel;

public sealed class MoneyTests
{
    [Fact]
    public void Create_Pkr_Should_Set_Currency()
    {
        var money = Money.Pkr(1500m);

        money.Amount.Should().Be(1500m);
        money.Currency.Should().Be("PKR");
    }

    [Fact]
    public void Create_Usd_Should_Set_Currency()
    {
        var money = Money.Usd(9.99m);

        money.Amount.Should().Be(9.99m);
        money.Currency.Should().Be("USD");
    }

    [Fact]
    public void Add_Same_Currency_Should_Return_Sum()
    {
        var a = Money.Pkr(1000m);
        var b = Money.Pkr(500m);

        var total = a.Add(b);

        total.Amount.Should().Be(1500m);
        total.Currency.Should().Be("PKR");
    }

    [Fact]
    public void Add_Different_Currency_Should_Throw()
    {
        var pkr = Money.Pkr(100m);
        var usd = Money.Usd(10m);

        var act = () => pkr.Add(usd);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*different currencies*");
    }

    [Fact]
    public void Subtract_Should_Return_Difference()
    {
        var a = Money.Pkr(1000m);
        var b = Money.Pkr(300m);

        var result = a.Subtract(b);

        result.Amount.Should().Be(700m);
    }

    [Fact]
    public void ApplyDiscount_Should_Reduce_Amount()
    {
        var money = Money.Pkr(1000m);

        var discounted = money.ApplyDiscount(20m);

        discounted.Amount.Should().Be(800m);
    }

    [Fact]
    public void ApplyDiscount_100_Percent_Should_Return_Zero()
    {
        var money = Money.Pkr(5000m);

        var discounted = money.ApplyDiscount(100m);

        discounted.Amount.Should().Be(0m);
    }

    [Fact]
    public void Negative_Amount_Should_Throw()
    {
        var act = () => new Money(-1m, "PKR");

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Amount_Should_Be_Rounded_To_Two_Decimals()
    {
        var money = new Money(19.999m, "PKR");

        money.Amount.Should().Be(20.00m);
    }

    [Fact]
    public void Zero_Should_Have_Correct_Defaults()
    {
        var zero = Money.Zero();

        zero.Amount.Should().Be(0m);
        zero.Currency.Should().Be("PKR");
    }

    [Fact]
    public void ToString_Should_Format_Correctly()
    {
        var money = Money.Pkr(2999.50m);

        money.ToString().Should().Contain("PKR").And.Contain("2,999.50");
    }
}
