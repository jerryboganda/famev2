using FAME.Modules.Assessment.Domain;
using FluentAssertions;
using Xunit;

namespace FAME.UnitTests.Assessment;

public sealed class QuestionTests
{
    [Fact]
    public void Create_Should_Set_Properties()
    {
        var bankId = Guid.CreateVersion7();
        var question = Question.Create(
            stem: "What is the most common cause?",
            questionBankId: bankId,
            subject: "Anatomy",
            topic: "Upper Limb",
            difficulty: DifficultyLevel.Medium);

        question.Stem.Should().Be("What is the most common cause?");
        question.QuestionBankId.Should().Be(bankId);
        question.Subject.Should().Be("Anatomy");
        question.Topic.Should().Be("Upper Limb");
        question.Difficulty.Should().Be(DifficultyLevel.Medium);
        question.IsApproved.Should().BeFalse();
        question.IsActive.Should().BeTrue();
    }

    [Fact]
    public void AddOption_Should_Add_To_Collection()
    {
        var question = Question.Create("Stem?", Guid.CreateVersion7());

        question.AddOption("A", "First option", true, "Correct!");
        question.AddOption("B", "Second option", false);
        question.AddOption("C", "Third option", false);
        question.AddOption("D", "Fourth option", false);

        question.Options.Should().HaveCount(4);
        question.Options.First().Label.Should().Be("A");
        question.Options.First().IsCorrect.Should().BeTrue();
    }

    [Fact]
    public void AddOption_SortOrder_Should_Auto_Increment()
    {
        var question = Question.Create("Stem?", Guid.CreateVersion7());

        question.AddOption("A", "First", false);
        question.AddOption("B", "Second", true);

        question.Options.ElementAt(0).SortOrder.Should().Be(0);
        question.Options.ElementAt(1).SortOrder.Should().Be(1);
    }

    [Fact]
    public void Approve_Should_Set_IsApproved_True()
    {
        var question = Question.Create("Stem?", Guid.CreateVersion7());

        question.Approve();

        question.IsApproved.Should().BeTrue();
    }

    [Fact]
    public void Reject_Should_Set_IsApproved_False()
    {
        var question = Question.Create("Stem?", Guid.CreateVersion7());
        question.Approve();

        question.Reject();

        question.IsApproved.Should().BeFalse();
    }

    [Fact]
    public void Deactivate_Should_Set_IsActive_False()
    {
        var question = Question.Create("Stem?", Guid.CreateVersion7());

        question.Deactivate();

        question.IsActive.Should().BeFalse();
    }
}
