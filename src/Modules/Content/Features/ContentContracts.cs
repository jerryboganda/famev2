namespace FAME.Modules.Content.Features;

// ── CMS Page DTOs ──────────────────────────────────────────

public sealed record CmsPageDto(
    Guid Id, string Title, string Slug, string Body,
    string? MetaDescription, string Status, int SortOrder,
    DateTimeOffset CreatedAt);

public sealed record CreatePageRequest(
    string Title, string Slug, string Body,
    string? MetaDescription, int SortOrder);

public sealed record UpdatePageRequest(
    string Title, string Slug, string Body,
    string? MetaDescription, int SortOrder);

// ── Blog Post DTOs ─────────────────────────────────────────

public sealed record BlogPostDto(
    Guid Id, string Title, string Slug, string Excerpt, string Body,
    string? FeaturedImageUrl, string? MetaDescription, string Status,
    Guid AuthorId, string AuthorName, DateTimeOffset? PublishedAt,
    string? Tags, DateTimeOffset CreatedAt);

public sealed record BlogPostListItemDto(
    Guid Id, string Title, string Slug, string Excerpt,
    string? FeaturedImageUrl, string Status,
    string AuthorName, DateTimeOffset? PublishedAt, string? Tags);

public sealed record CreateBlogPostRequest(
    string Title, string Slug, string Excerpt, string Body,
    string? FeaturedImageUrl, string? MetaDescription, string? Tags);

public sealed record UpdateBlogPostRequest(
    string Title, string Slug, string Excerpt, string Body,
    string? FeaturedImageUrl, string? MetaDescription, string? Tags);

// ── FAQ DTOs ───────────────────────────────────────────────

public sealed record FaqDto(
    Guid Id, string Question, string Answer,
    string Category, int SortOrder, bool IsPublished);

public sealed record CreateFaqRequest(
    string Question, string Answer,
    string Category, int SortOrder);

public sealed record UpdateFaqRequest(
    string Question, string Answer,
    string Category, int SortOrder);

public sealed record MessageResponse(string Message);
