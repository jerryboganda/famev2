using FluentValidation;

namespace FAME.Modules.Catalog.Features;

public sealed class CreateExamTrackValidator : AbstractValidator<CreateExamTrackRequest>
{
    public CreateExamTrackValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(150)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$")
            .WithMessage("Slug must be lowercase alphanumeric with hyphens.");
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.IconUrl).MaximumLength(500);
    }
}

public sealed class UpdateExamTrackValidator : AbstractValidator<UpdateExamTrackRequest>
{
    public UpdateExamTrackValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(150)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$")
            .WithMessage("Slug must be lowercase alphanumeric with hyphens.");
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.IconUrl).MaximumLength(500);
    }
}

public sealed class CreateCourseValidator : AbstractValidator<CreateCourseRequest>
{
    public CreateCourseValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(300)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$")
            .WithMessage("Slug must be lowercase alphanumeric with hyphens.");
        RuleFor(x => x.ExamTrackId).NotEmpty();
        RuleFor(x => x.Subtitle).MaximumLength(500);
        RuleFor(x => x.Description).MaximumLength(5000);
        RuleFor(x => x.ThumbnailUrl).MaximumLength(500);
        RuleFor(x => x.PricePkr).GreaterThanOrEqualTo(0).When(x => x.PricePkr.HasValue);
        RuleFor(x => x.PriceUsd).GreaterThanOrEqualTo(0).When(x => x.PriceUsd.HasValue);
        RuleFor(x => x.InstructorName).MaximumLength(200);
        RuleFor(x => x.Level).IsInEnum();
    }
}

public sealed class UpdateCourseValidator : AbstractValidator<UpdateCourseRequest>
{
    public UpdateCourseValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(300)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$")
            .WithMessage("Slug must be lowercase alphanumeric with hyphens.");
        RuleFor(x => x.Subtitle).MaximumLength(500);
        RuleFor(x => x.Description).MaximumLength(5000);
        RuleFor(x => x.ThumbnailUrl).MaximumLength(500);
        RuleFor(x => x.PreviewVideoUrl).MaximumLength(500);
        RuleFor(x => x.PricePkr).GreaterThanOrEqualTo(0).When(x => x.PricePkr.HasValue);
        RuleFor(x => x.PriceUsd).GreaterThanOrEqualTo(0).When(x => x.PriceUsd.HasValue);
        RuleFor(x => x.InstructorName).MaximumLength(200);
        RuleFor(x => x.Level).IsInEnum();
    }
}

public sealed class CreateSectionValidator : AbstractValidator<CreateSectionRequest>
{
    public CreateSectionValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Description).MaximumLength(1000);
    }
}

public sealed class UpdateSectionValidator : AbstractValidator<UpdateSectionRequest>
{
    public UpdateSectionValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Description).MaximumLength(1000);
    }
}

public sealed class CreateLectureValidator : AbstractValidator<CreateLectureRequest>
{
    public CreateLectureValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.VideoUrl).MaximumLength(1000);
        RuleFor(x => x.DurationMinutes).GreaterThanOrEqualTo(0);
    }
}

public sealed class UpdateLectureValidator : AbstractValidator<UpdateLectureRequest>
{
    public UpdateLectureValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.VideoUrl).MaximumLength(1000);
        RuleFor(x => x.DurationMinutes).GreaterThanOrEqualTo(0);
    }
}
