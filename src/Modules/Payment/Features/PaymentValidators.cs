using FluentValidation;

namespace FAME.Modules.Payment.Features;

public sealed class CreateOrderValidator : AbstractValidator<CreateOrderRequest>
{
    private static readonly string[] ValidGateways = ["Manual", "JazzCash", "Easypaisa", "Stripe", "BankTransfer"];

    public CreateOrderValidator()
    {
        RuleFor(x => x.PlanId).NotEmpty();
        RuleFor(x => x.Gateway).Must(g => ValidGateways.Contains(g))
            .WithMessage("Gateway must be Manual, JazzCash, Easypaisa, Stripe, or BankTransfer.");
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(3);
        RuleFor(x => x.CouponCode).MaximumLength(50).When(x => x.CouponCode is not null);
    }
}

public sealed class CreateCouponValidator : AbstractValidator<CreateCouponRequest>
{
    private static readonly string[] ValidTypes = ["Percentage", "FixedAmount"];

    public CreateCouponValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Type).Must(t => ValidTypes.Contains(t))
            .WithMessage("Type must be Percentage or FixedAmount.");
        RuleFor(x => x.Value).GreaterThan(0);
        RuleFor(x => x.MaxUsages).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MaxDiscountAmount).GreaterThan(0).When(x => x.MaxDiscountAmount.HasValue);
        RuleFor(x => x.Value).LessThanOrEqualTo(100)
            .When(x => x.Type == "Percentage")
            .WithMessage("Percentage value must be 100 or less.");
    }
}

public sealed class UpdateCouponValidator : AbstractValidator<UpdateCouponRequest>
{
    private static readonly string[] ValidTypes = ["Percentage", "FixedAmount"];

    public UpdateCouponValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Type).Must(t => ValidTypes.Contains(t))
            .WithMessage("Type must be Percentage or FixedAmount.");
        RuleFor(x => x.Value).GreaterThan(0);
        RuleFor(x => x.MaxUsages).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Value).LessThanOrEqualTo(100)
            .When(x => x.Type == "Percentage")
            .WithMessage("Percentage value must be 100 or less.");
    }
}

public sealed class ValidateCouponValidator : AbstractValidator<ValidateCouponRequest>
{
    public ValidateCouponValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.OriginalAmount).GreaterThan(0);
    }
}
