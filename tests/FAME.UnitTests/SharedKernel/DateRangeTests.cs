using FAME.SharedKernel.Domain;
using FluentAssertions;
using Xunit;

namespace FAME.UnitTests.SharedKernel;

public sealed class DateRangeTests
{
    [Fact]
    public void Create_Valid_Range_Should_Succeed()
    {
        var start = DateTimeOffset.UtcNow;
        var end = start.AddDays(30);

        var range = new DateRange(start, end);

        range.Start.Should().Be(start);
        range.End.Should().Be(end);
        range.Duration.Should().Be(TimeSpan.FromDays(30));
    }

    [Fact]
    public void End_Before_Start_Should_Throw()
    {
        var now = DateTimeOffset.UtcNow;

        var act = () => new DateRange(now, now.AddHours(-1));

        act.Should().Throw<ArgumentException>()
            .WithMessage("*after start*");
    }

    [Fact]
    public void Contains_Should_Return_True_For_Date_In_Range()
    {
        var start = DateTimeOffset.UtcNow.AddDays(-5);
        var end = DateTimeOffset.UtcNow.AddDays(5);
        var range = new DateRange(start, end);

        range.Contains(DateTimeOffset.UtcNow).Should().BeTrue();
    }

    [Fact]
    public void Contains_Should_Return_False_For_Date_Outside_Range()
    {
        var start = DateTimeOffset.UtcNow.AddDays(-10);
        var end = DateTimeOffset.UtcNow.AddDays(-5);
        var range = new DateRange(start, end);

        range.Contains(DateTimeOffset.UtcNow).Should().BeFalse();
    }

    [Fact]
    public void IsActive_Should_Be_True_For_Current_Range()
    {
        var range = new DateRange(
            DateTimeOffset.UtcNow.AddDays(-1),
            DateTimeOffset.UtcNow.AddDays(1));

        range.IsActive().Should().BeTrue();
    }

    [Fact]
    public void IsActive_Should_Be_False_For_Past_Range()
    {
        var range = new DateRange(
            DateTimeOffset.UtcNow.AddDays(-30),
            DateTimeOffset.UtcNow.AddDays(-1));

        range.IsActive().Should().BeFalse();
    }
}
