using FluentValidation;

namespace FAME.Modules.Communication.Features;

public sealed class CreateAnnouncementValidator : AbstractValidator<CreateAnnouncementRequest>
{
    private static readonly string[] ValidAudiences = ["All", "Students", "Instructors", "Admins"];

    public CreateAnnouncementValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Content).NotEmpty();
        RuleFor(x => x.Audience)
            .NotEmpty()
            .Must(a => ValidAudiences.Contains(a))
            .WithMessage($"Audience must be one of: {string.Join(", ", ValidAudiences)}");
    }
}

public sealed class UpdateAnnouncementValidator : AbstractValidator<UpdateAnnouncementRequest>
{
    private static readonly string[] ValidAudiences = ["All", "Students", "Instructors", "Admins"];

    public UpdateAnnouncementValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Content).NotEmpty();
        RuleFor(x => x.Audience)
            .NotEmpty()
            .Must(a => ValidAudiences.Contains(a))
            .WithMessage($"Audience must be one of: {string.Join(", ", ValidAudiences)}");
    }
}

public sealed class CreateTicketValidator : AbstractValidator<CreateTicketRequest>
{
    private static readonly string[] ValidCategories =
        ["General", "Technical", "Billing", "Content", "Account", "Exam", "Course"];
    private static readonly string[] ValidPriorities = ["Low", "Normal", "High", "Urgent"];

    public CreateTicketValidator()
    {
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Message).NotEmpty();
        RuleFor(x => x.Category)
            .NotEmpty()
            .Must(c => ValidCategories.Contains(c))
            .WithMessage($"Category must be one of: {string.Join(", ", ValidCategories)}");
        RuleFor(x => x.Priority)
            .NotEmpty()
            .Must(p => ValidPriorities.Contains(p))
            .WithMessage($"Priority must be one of: {string.Join(", ", ValidPriorities)}");
    }
}

public sealed class ReplyTicketValidator : AbstractValidator<ReplyTicketRequest>
{
    public ReplyTicketValidator()
    {
        RuleFor(x => x.Body).NotEmpty().MaximumLength(5000);
    }
}
