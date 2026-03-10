using FluentValidation;

namespace FAME.Modules.Enrollment.Features;

public sealed class CreatePlanValidator : AbstractValidator<CreatePlanRequest>
{
    private static readonly string[] ValidIntervals = ["OneTime", "Monthly", "Quarterly", "Yearly"];

    public CreatePlanValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(200)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug must be lowercase alphanumeric with hyphens.");
        RuleFor(x => x.PricePkr).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DurationDays).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Interval).Must(i => ValidIntervals.Contains(i))
            .WithMessage("Interval must be OneTime, Monthly, Quarterly, or Yearly.");
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.PriceUsd).GreaterThanOrEqualTo(0).When(x => x.PriceUsd.HasValue);
    }
}

public sealed class UpdatePlanValidator : AbstractValidator<UpdatePlanRequest>
{
    private static readonly string[] ValidIntervals = ["OneTime", "Monthly", "Quarterly", "Yearly"];

    public UpdatePlanValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(200)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug must be lowercase alphanumeric with hyphens.");
        RuleFor(x => x.PricePkr).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DurationDays).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Interval).Must(i => ValidIntervals.Contains(i))
            .WithMessage("Interval must be OneTime, Monthly, Quarterly, or Yearly.");
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.PriceUsd).GreaterThanOrEqualTo(0).When(x => x.PriceUsd.HasValue);
    }
}

public sealed class EnrollRequestValidator : AbstractValidator<EnrollRequest>
{
    public EnrollRequestValidator()
    {
        RuleFor(x => x.PlanId).NotEmpty();
        RuleFor(x => x.AmountPaid).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(3);
    }
}

public sealed class UpdateProgressValidator : AbstractValidator<UpdateProgressRequest>
{
    public UpdateProgressValidator()
    {
        RuleFor(x => x.CourseId).NotEmpty();
        RuleFor(x => x.PositionSeconds).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TimeSpent).GreaterThanOrEqualTo(0);
    }
}

public sealed class CompleteLectureValidator : AbstractValidator<CompleteLectureRequest>
{
    public CompleteLectureValidator()
    {
        RuleFor(x => x.CourseId).NotEmpty();
        RuleFor(x => x.LectureId).NotEmpty();
    }
}
