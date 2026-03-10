using FAME.SharedKernel.Domain;

namespace FAME.Modules.Content.Domain;

public enum PageStatus
{
    Draft,
    Published,
    Archived
}

/// <summary>
/// Static CMS page (e.g., About, Terms, Privacy, Contact).
/// </summary>
public sealed class CmsPage : AuditableEntity
{
    public string Title { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public string? MetaDescription { get; private set; }
    public PageStatus Status { get; private set; }
    public int SortOrder { get; private set; }

    private CmsPage() { }

    public static CmsPage Create(string title, string slug, string body,
        string? metaDescription = null, int sortOrder = 0)
    {
        return new CmsPage
        {
            Title = title,
            Slug = slug.ToLowerInvariant(),
            Body = body,
            MetaDescription = metaDescription,
            Status = PageStatus.Draft,
            SortOrder = sortOrder
        };
    }

    public void Update(string title, string slug, string body,
        string? metaDescription, int sortOrder)
    {
        Title = title;
        Slug = slug.ToLowerInvariant();
        Body = body;
        MetaDescription = metaDescription;
        SortOrder = sortOrder;
    }

    public void Publish() => Status = PageStatus.Published;
    public void Unpublish() => Status = PageStatus.Draft;
    public void Archive() => Status = PageStatus.Archived;
}

/// <summary>
/// Blog post for SEO + content marketing.
/// </summary>
public sealed class BlogPost : AuditableEntity
{
    public string Title { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string Excerpt { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public string? FeaturedImageUrl { get; private set; }
    public string? MetaDescription { get; private set; }
    public PageStatus Status { get; private set; }
    public Guid AuthorId { get; private set; }
    public string AuthorName { get; private set; } = string.Empty;
    public DateTimeOffset? PublishedAt { get; private set; }
    public string? Tags { get; private set; }

    private BlogPost() { }

    public static BlogPost Create(string title, string slug, string excerpt,
        string body, Guid authorId, string authorName,
        string? featuredImageUrl = null, string? metaDescription = null,
        string? tags = null)
    {
        return new BlogPost
        {
            Title = title,
            Slug = slug.ToLowerInvariant(),
            Excerpt = excerpt,
            Body = body,
            AuthorId = authorId,
            AuthorName = authorName,
            FeaturedImageUrl = featuredImageUrl,
            MetaDescription = metaDescription,
            Status = PageStatus.Draft,
            Tags = tags
        };
    }

    public void Update(string title, string slug, string excerpt, string body,
        string? featuredImageUrl, string? metaDescription, string? tags)
    {
        Title = title;
        Slug = slug.ToLowerInvariant();
        Excerpt = excerpt;
        Body = body;
        FeaturedImageUrl = featuredImageUrl;
        MetaDescription = metaDescription;
        Tags = tags;
    }

    public void Publish()
    {
        Status = PageStatus.Published;
        PublishedAt ??= DateTimeOffset.UtcNow;
    }

    public void Unpublish() => Status = PageStatus.Draft;
    public void Archive() => Status = PageStatus.Archived;
}

/// <summary>
/// Frequently asked question.
/// </summary>
public sealed class Faq : AuditableEntity
{
    public string Question { get; private set; } = string.Empty;
    public string Answer { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public int SortOrder { get; private set; }
    public bool IsPublished { get; private set; }

    private Faq() { }

    public static Faq Create(string question, string answer,
        string category, int sortOrder = 0)
    {
        return new Faq
        {
            Question = question,
            Answer = answer,
            Category = category,
            SortOrder = sortOrder,
            IsPublished = true
        };
    }

    public void Update(string question, string answer, string category, int sortOrder)
    {
        Question = question;
        Answer = answer;
        Category = category;
        SortOrder = sortOrder;
    }

    public void Publish() => IsPublished = true;
    public void Unpublish() => IsPublished = false;
}
