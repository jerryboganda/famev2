using FAME.SharedKernel.Domain;
using FluentAssertions;
using Xunit;

namespace FAME.UnitTests.SharedKernel;

public sealed class ResultTests
{
    [Fact]
    public void Success_Should_Contain_Value()
    {
        var result = Result<int>.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Value.Should().Be(42);
    }

    [Fact]
    public void Failure_Should_Contain_Error()
    {
        var error = Error.NotFound("Course", Guid.Empty);
        var result = Result<int>.Failure(error);

        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Course.NotFound");
    }

    [Fact]
    public void Accessing_Value_On_Failure_Should_Throw()
    {
        var result = Result<string>.Failure(Error.Validation("bad"));

        var act = () => _ = result.Value;

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Accessing_Error_On_Success_Should_Throw()
    {
        var result = Result<string>.Success("ok");

        var act = () => _ = result.Error;

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Match_Should_Invoke_Correct_Branch()
    {
        var success = Result<int>.Success(10);
        var failure = Result<int>.Failure(Error.Validation("oops"));

        var s = success.Match(v => $"ok:{v}", e => $"err:{e.Code}");
        var f = failure.Match(v => $"ok:{v}", e => $"err:{e.Code}");

        s.Should().Be("ok:10");
        f.Should().Be("err:Validation");
    }

    [Fact]
    public void Implicit_Conversion_From_Value_Should_Create_Success()
    {
        Result<string> result = "hello";

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("hello");
    }

    [Fact]
    public void Implicit_Conversion_From_Error_Should_Create_Failure()
    {
        Result<string> result = Error.Unauthorized();

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Unauthorized");
    }

    [Fact]
    public void NonGeneric_Result_Success()
    {
        var result = Result.Success();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
    }

    [Fact]
    public void NonGeneric_Result_Failure()
    {
        var result = Result.Failure(Error.Conflict("dup"));

        result.IsFailure.Should().BeTrue();
        result.Error.Message.Should().Be("dup");
    }
}
