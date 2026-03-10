using FAME.SharedKernel.Domain;
using FluentAssertions;
using Xunit;

namespace FAME.UnitTests.SharedKernel;

public sealed class SlugTests
{
    [Theory]
    [InlineData("PLAB 1 Anatomy", "plab-1-anatomy")]
    [InlineData("Hello World!", "hello-world")]
    [InlineData("  Multiple   Spaces  ", "multiple-spaces")]
    [InlineData("Special @#$ Characters", "special-characters")]
    [InlineData("Already-Slug", "already-slug")]
    [InlineData("UPPERCASE", "uppercase")]
    public void Slug_Should_Be_Normalized(string input, string expected)
    {
        var slug = new Slug(input);

        slug.Value.Should().Be(expected);
    }

    [Fact]
    public void Slug_FromTitle_Should_Work()
    {
        var slug = Slug.FromTitle("Test Course Title");

        slug.Value.Should().Be("test-course-title");
    }

    [Fact]
    public void Slug_Implicit_String_Conversion()
    {
        var slug = new Slug("My Test");

        string value = slug;

        value.Should().Be("my-test");
    }

    [Fact]
    public void Null_Or_Empty_Should_Throw()
    {
        var act1 = () => new Slug(null!);
        var act2 = () => new Slug("");
        var act3 = () => new Slug("   ");

        act1.Should().Throw<ArgumentException>();
        act2.Should().Throw<ArgumentException>();
        act3.Should().Throw<ArgumentException>();
    }
}
