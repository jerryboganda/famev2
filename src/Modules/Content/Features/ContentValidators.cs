using FluentValidation;

namespace FAME.Modules.Content.Features;

public sealed class CreatePageValidator : AbstractValidator<CreatePageRequest>
{
    public CreatePageValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(500)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug must be lowercase kebab-case.");
        RuleFor(x => x.Body).NotEmpty();
    }
}

public sealed class UpdatePageValidator : AbstractValidator<UpdatePageRequest>
{
    public UpdatePageValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(500)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug must be lowercase kebab-case.");
        RuleFor(x => x.Body).NotEmpty();
    }
}

public sealed class CreateBlogPostValidator : AbstractValidator<CreateBlogPostRequest>
{
    public CreateBlogPostValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(500)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug must be lowercase kebab-case.");
        RuleFor(x => x.Excerpt).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Body).NotEmpty();
    }
}

public sealed class UpdateBlogPostValidator : AbstractValidator<UpdateBlogPostRequest>
{
    public UpdateBlogPostValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(500)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug must be lowercase kebab-case.");
        RuleFor(x => x.Excerpt).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Body).NotEmpty();
    }
}

public sealed class CreateFaqValidator : AbstractValidator<CreateFaqRequest>
{
    public CreateFaqValidator()
    {
        RuleFor(x => x.Question).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Answer).NotEmpty();
        RuleFor(x => x.Category).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpdateFaqValidator : AbstractValidator<UpdateFaqRequest>
{
    public UpdateFaqValidator()
    {
        RuleFor(x => x.Question).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Answer).NotEmpty();
        RuleFor(x => x.Category).NotEmpty().MaximumLength(200);
    }
}
