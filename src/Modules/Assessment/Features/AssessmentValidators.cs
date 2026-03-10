using FluentValidation;

namespace FAME.Modules.Assessment.Features;

// ── Question Bank Validators ───────────────────────────────────

public sealed class CreateQuestionBankValidator : AbstractValidator<CreateQuestionBankRequest>
{
    public CreateQuestionBankValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(200)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug must be lowercase alphanumeric with hyphens.");
        RuleFor(x => x.Description).MaximumLength(2000);
    }
}

public sealed class UpdateQuestionBankValidator : AbstractValidator<UpdateQuestionBankRequest>
{
    public UpdateQuestionBankValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(200)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug must be lowercase alphanumeric with hyphens.");
        RuleFor(x => x.Description).MaximumLength(2000);
    }
}

// ── Question Validators ────────────────────────────────────────

public sealed class CreateQuestionValidator : AbstractValidator<CreateQuestionRequest>
{
    private static readonly string[] ValidDifficulties = ["Easy", "Medium", "Hard"];

    public CreateQuestionValidator()
    {
        RuleFor(x => x.Stem).NotEmpty().MaximumLength(5000);
        RuleFor(x => x.QuestionBankId).NotEmpty();
        RuleFor(x => x.Explanation).MaximumLength(5000);
        RuleFor(x => x.ImageUrl).MaximumLength(500);
        RuleFor(x => x.Difficulty).Must(d => ValidDifficulties.Contains(d))
            .WithMessage("Difficulty must be Easy, Medium, or Hard.");
        RuleFor(x => x.Subject).MaximumLength(200);
        RuleFor(x => x.Topic).MaximumLength(200);

        When(x => x.Options is { Count: > 0 }, () =>
        {
            RuleFor(x => x.Options!.Count).GreaterThanOrEqualTo(2)
                .WithMessage("At least 2 options are required.");
            RuleForEach(x => x.Options).ChildRules(option =>
            {
                option.RuleFor(o => o.Label).NotEmpty().MaximumLength(5);
                option.RuleFor(o => o.Text).NotEmpty().MaximumLength(2000);
            });
        });

        When(x => x.Tags is { Count: > 0 }, () =>
        {
            RuleForEach(x => x.Tags).NotEmpty().MaximumLength(100);
        });
    }
}

public sealed class UpdateQuestionValidator : AbstractValidator<UpdateQuestionRequest>
{
    private static readonly string[] ValidDifficulties = ["Easy", "Medium", "Hard"];

    public UpdateQuestionValidator()
    {
        RuleFor(x => x.Stem).NotEmpty().MaximumLength(5000);
        RuleFor(x => x.Explanation).MaximumLength(5000);
        RuleFor(x => x.ImageUrl).MaximumLength(500);
        RuleFor(x => x.Difficulty).Must(d => ValidDifficulties.Contains(d))
            .WithMessage("Difficulty must be Easy, Medium, or Hard.");
        RuleFor(x => x.Subject).MaximumLength(200);
        RuleFor(x => x.Topic).MaximumLength(200);

        When(x => x.Options is { Count: > 0 }, () =>
        {
            RuleFor(x => x.Options!.Count).GreaterThanOrEqualTo(2)
                .WithMessage("At least 2 options are required.");
            RuleForEach(x => x.Options).ChildRules(option =>
            {
                option.RuleFor(o => o.Label).NotEmpty().MaximumLength(5);
                option.RuleFor(o => o.Text).NotEmpty().MaximumLength(2000);
            });
        });

        When(x => x.Tags is { Count: > 0 }, () =>
        {
            RuleForEach(x => x.Tags).NotEmpty().MaximumLength(100);
        });
    }
}

// ── Exam Validators ────────────────────────────────────────────

public sealed class CreateExamValidator : AbstractValidator<CreateExamRequest>
{
    private static readonly string[] ValidTypes = ["Practice", "Mock", "ChapterTest", "FinalExam", "CustomTest"];

    public CreateExamValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(300)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug must be lowercase alphanumeric with hyphens.");
        RuleFor(x => x.TotalQuestions).GreaterThan(0).LessThanOrEqualTo(500);
        RuleFor(x => x.Type).Must(t => ValidTypes.Contains(t))
            .WithMessage("Type must be Practice, Mock, ChapterTest, FinalExam, or CustomTest.");
        RuleFor(x => x.Description).MaximumLength(3000);
        RuleFor(x => x.TimeLimitMinutes).GreaterThan(0).When(x => x.TimeLimitMinutes.HasValue);
        RuleFor(x => x.PassingPercentage).InclusiveBetween(1, 100).When(x => x.PassingPercentage.HasValue);
        RuleFor(x => x.MaxAttempts).GreaterThan(0).When(x => x.MaxAttempts.HasValue);
    }
}

public sealed class UpdateExamValidator : AbstractValidator<UpdateExamRequest>
{
    private static readonly string[] ValidTypes = ["Practice", "Mock", "ChapterTest", "FinalExam", "CustomTest"];

    public UpdateExamValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(300)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug must be lowercase alphanumeric with hyphens.");
        RuleFor(x => x.TotalQuestions).GreaterThan(0).LessThanOrEqualTo(500);
        RuleFor(x => x.Type).Must(t => ValidTypes.Contains(t))
            .WithMessage("Type must be Practice, Mock, ChapterTest, FinalExam, or CustomTest.");
        RuleFor(x => x.Description).MaximumLength(3000);
        RuleFor(x => x.TimeLimitMinutes).GreaterThan(0).When(x => x.TimeLimitMinutes.HasValue);
        RuleFor(x => x.PassingPercentage).InclusiveBetween(1, 100).When(x => x.PassingPercentage.HasValue);
        RuleFor(x => x.MaxAttempts).GreaterThan(0).When(x => x.MaxAttempts.HasValue);
    }
}

// ── Attempt Validators ─────────────────────────────────────────

public sealed class StartExamValidator : AbstractValidator<StartExamRequest>
{
    public StartExamValidator()
    {
        RuleFor(x => x.ExamId).NotEmpty();
    }
}

public sealed class SubmitAnswerValidator : AbstractValidator<SubmitAnswerRequest>
{
    public SubmitAnswerValidator()
    {
        RuleFor(x => x.QuestionId).NotEmpty();
        RuleFor(x => x.TimeSpentSeconds).GreaterThanOrEqualTo(0);
    }
}
