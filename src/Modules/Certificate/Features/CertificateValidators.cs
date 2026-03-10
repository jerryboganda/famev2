using FluentValidation;

namespace FAME.Modules.Certificate.Features;

public sealed class CreateTemplateValidator : AbstractValidator<CreateTemplateRequest>
{
    public CreateTemplateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(300);
        RuleFor(x => x.TemplateHtml).NotEmpty();
    }
}

public sealed class UpdateTemplateValidator : AbstractValidator<UpdateTemplateRequest>
{
    public UpdateTemplateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(300);
        RuleFor(x => x.TemplateHtml).NotEmpty();
    }
}

public sealed class IssueCertificateValidator : AbstractValidator<IssueCertificateRequest>
{
    public IssueCertificateValidator()
    {
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.TemplateId).NotEmpty();
        RuleFor(x => x.StudentName).NotEmpty().MaximumLength(300);
        RuleFor(x => x.CourseName).NotEmpty().MaximumLength(500);
        RuleFor(x => x.ScorePercentage)
            .InclusiveBetween(0, 100)
            .When(x => x.ScorePercentage.HasValue);
    }
}

public sealed class RevokeCertificateValidator : AbstractValidator<RevokeCertificateRequest>
{
    public RevokeCertificateValidator()
    {
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(1000);
    }
}
