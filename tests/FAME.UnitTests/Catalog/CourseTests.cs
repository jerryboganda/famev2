using FAME.Modules.Catalog.Domain;
using FluentAssertions;
using Xunit;

namespace FAME.UnitTests.Catalog;

public sealed class CourseTests
{
    [Fact]
    public void Create_Should_Set_Defaults()
    {
        var trackId = Guid.CreateVersion7();
        var course = Course.Create("Anatomy 101", "anatomy-101", trackId);

        course.Title.Should().Be("Anatomy 101");
        course.Slug.Should().Be("anatomy-101");
        course.ExamTrackId.Should().Be(trackId);
        course.Status.Should().Be(CourseStatus.Draft);
        course.Level.Should().Be(DifficultyLevel.Beginner);
        course.IsFeatured.Should().BeFalse();
        course.PublishedAt.Should().BeNull();
    }

    [Fact]
    public void Create_Should_Raise_CourseCreated_Event()
    {
        var course = Course.Create("Test", "test", Guid.CreateVersion7());

        course.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<CatalogEvents.CourseCreated>();
    }

    [Fact]
    public void Publish_Should_Set_Status_And_Date()
    {
        var course = Course.Create("Test", "test", Guid.CreateVersion7());

        course.Publish();

        course.Status.Should().Be(CourseStatus.Published);
        course.PublishedAt.Should().NotBeNull();
        course.DomainEvents.Should().HaveCount(2); // Created + Published
    }

    [Fact]
    public void Publish_When_Already_Published_Should_Be_Idempotent()
    {
        var course = Course.Create("Test", "test", Guid.CreateVersion7());
        course.Publish();
        var publishedAt = course.PublishedAt;

        course.Publish();

        course.PublishedAt.Should().Be(publishedAt);
        course.DomainEvents.Should().HaveCount(2); // no extra event
    }

    [Fact]
    public void Unpublish_Should_Set_Draft()
    {
        var course = Course.Create("Test", "test", Guid.CreateVersion7());
        course.Publish();

        course.Unpublish();

        course.Status.Should().Be(CourseStatus.Draft);
    }

    [Fact]
    public void Archive_Should_Set_Archived()
    {
        var course = Course.Create("Test", "test", Guid.CreateVersion7());

        course.Archive();

        course.Status.Should().Be(CourseStatus.Archived);
    }

    [Fact]
    public void ClearDomainEvents_Should_Remove_All()
    {
        var course = Course.Create("Test", "test", Guid.CreateVersion7());
        course.Publish();

        course.ClearDomainEvents();

        course.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void Create_With_Pricing_Should_Set_Amounts()
    {
        var course = Course.Create("Priced", "priced", Guid.CreateVersion7(),
            pricePkr: 2999m, priceUsd: 9.99m);

        course.PricePkr.Should().Be(2999m);
        course.PriceUsd.Should().Be(9.99m);
    }
}
