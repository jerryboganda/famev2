using FluentValidation;

namespace FAME.Modules.Analytics.Features;

public sealed class CreateAuditLogValidator : AbstractValidator<CreateAuditLogRequest>
{
    public CreateAuditLogValidator()
    {
        RuleFor(x => x.EntityType).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Action).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
    }
}

public sealed class CreateFeatureFlagValidator : AbstractValidator<CreateFeatureFlagRequest>
{
    public CreateFeatureFlagValidator()
    {
        RuleFor(x => x.Key).NotEmpty().MaximumLength(200)
            .Matches(@"^[a-z0-9]+(?:[._-][a-z0-9]+)*$")
            .WithMessage("Key must be lowercase with dots, hyphens, or underscores.");
    }
}
