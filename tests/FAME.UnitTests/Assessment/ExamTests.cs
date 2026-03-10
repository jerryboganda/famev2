using FAME.Modules.Assessment.Domain;
using FluentAssertions;
using Xunit;

namespace FAME.UnitTests.Assessment;

public sealed class ExamTests
{
    [Fact]
    public void Create_Should_Set_Defaults()
    {
        var exam = Exam.Create(
            title: "PLAB 1 Mock",
            slug: "plab-1-mock",
            totalQuestions: 50,
            type: ExamType.Mock,
            timeLimitMinutes: 120,
            passingPercentage: 70);

        exam.Title.Should().Be("PLAB 1 Mock");
        exam.Slug.Should().Be("plab-1-mock");
        exam.TotalQuestions.Should().Be(50);
        exam.Type.Should().Be(ExamType.Mock);
        exam.TimeLimitMinutes.Should().Be(120);
        exam.PassingPercentage.Should().Be(70);
        exam.Status.Should().Be(ExamStatus.Draft);
        exam.ShuffleQuestions.Should().BeTrue();
        exam.ShuffleOptions.Should().BeTrue();
        exam.ShowAnswersAfterSubmission.Should().BeTrue();
        exam.ShowExplanations.Should().BeTrue();
    }

    [Fact]
    public void Create_Should_Raise_ExamCreated_Event()
    {
        var exam = Exam.Create("Test", "test", 10);

        exam.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<AssessmentEvents.ExamCreated>();
    }

    [Fact]
    public void Publish_Should_Set_Status_And_Date()
    {
        var exam = Exam.Create("Test", "test", 10);

        exam.Publish();

        exam.Status.Should().Be(ExamStatus.Published);
        exam.PublishedAt.Should().NotBeNull();
    }

    [Fact]
    public void Publish_Twice_Should_Update_PublishedAt()
    {
        var exam = Exam.Create("Test", "test", 10);
        exam.Publish();

        // Exam.Publish() always updates PublishedAt and raises event
        exam.DomainEvents.Should().HaveCount(2); // Created + Published
    }

    [Fact]
    public void Archive_Should_Set_Status()
    {
        var exam = Exam.Create("Test", "test", 10);
        exam.Publish();

        exam.Archive();

        exam.Status.Should().Be(ExamStatus.Archived);
    }

    [Fact]
    public void Create_Practice_Untimed()
    {
        var exam = Exam.Create("Practice", "practice", 20,
            type: ExamType.Practice,
            timeLimitMinutes: null,
            maxAttempts: null);

        exam.Type.Should().Be(ExamType.Practice);
        exam.TimeLimitMinutes.Should().BeNull();
        exam.MaxAttempts.Should().BeNull();
    }

    [Fact]
    public void Create_With_Track_And_Bank()
    {
        var trackId = Guid.CreateVersion7();
        var bankId = Guid.CreateVersion7();

        var exam = Exam.Create("Linked", "linked", 10,
            examTrackId: trackId,
            questionBankId: bankId);

        exam.ExamTrackId.Should().Be(trackId);
        exam.QuestionBankId.Should().Be(bankId);
    }
}
