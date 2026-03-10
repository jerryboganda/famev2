using FluentValidation;

namespace FAME.Modules.Ambassador.Features;

public sealed class CreateReferralCodeValidator : AbstractValidator<CreateReferralCodeRequest>
{
    public CreateReferralCodeValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50)
            .Matches(@"^[A-Za-z0-9_-]+$")
            .WithMessage("Code must be alphanumeric with hyphens or underscores.");
        RuleFor(x => x.CommissionPercentage)
            .InclusiveBetween(0, 100);
        RuleFor(x => x.DiscountPercentage)
            .InclusiveBetween(0, 100)
            .When(x => x.DiscountPercentage.HasValue);
    }
}

public sealed class UpdateReferralCodeValidator : AbstractValidator<UpdateReferralCodeRequest>
{
    public UpdateReferralCodeValidator()
    {
        RuleFor(x => x.CommissionPercentage).InclusiveBetween(0, 100);
        RuleFor(x => x.DiscountPercentage)
            .InclusiveBetween(0, 100)
            .When(x => x.DiscountPercentage.HasValue);
    }
}

public sealed class CreateConversionValidator : AbstractValidator<CreateConversionRequest>
{
    public CreateConversionValidator()
    {
        RuleFor(x => x.ReferralCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ReferredUserId).NotEmpty();
        RuleFor(x => x.OrderAmount).GreaterThan(0);
    }
}
