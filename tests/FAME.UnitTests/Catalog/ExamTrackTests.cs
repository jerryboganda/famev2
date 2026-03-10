using FAME.Modules.Catalog.Domain;
using FluentAssertions;
using Xunit;

namespace FAME.UnitTests.Catalog;

public sealed class ExamTrackTests
{
    [Fact]
    public void Create_Should_Set_Properties()
    {
        var track = ExamTrack.Create("PLAB 1", "plab-1", "UK exam", sortOrder: 1);

        track.Name.Should().Be("PLAB 1");
        track.Slug.Should().Be("plab-1");
        track.Description.Should().Be("UK exam");
        track.SortOrder.Should().Be(1);
        track.IsActive.Should().BeTrue();
        track.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Deactivate_Should_Set_IsActive_False()
    {
        var track = ExamTrack.Create("Test", "test");

        track.Deactivate();

        track.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Activate_After_Deactivate_Should_Restore()
    {
        var track = ExamTrack.Create("Test", "test");
        track.Deactivate();

        track.Activate();

        track.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Update_Should_Change_Properties()
    {
        var track = ExamTrack.Create("Old", "old");

        track.Update("New Name", "new-name", "New desc", "/icon.png", 5);

        track.Name.Should().Be("New Name");
        track.Slug.Should().Be("new-name");
        track.Description.Should().Be("New desc");
        track.IconUrl.Should().Be("/icon.png");
        track.SortOrder.Should().Be(5);
    }
}
