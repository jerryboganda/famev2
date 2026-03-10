using FAME.Infrastructure.Persistence;
using FAME.Modules.Content.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FAME.Modules.Content.Features.Blog;

// ── Queries ────────────────────────────────────────────────

public sealed record ListBlogPostsQuery(bool PublishedOnly, string? Tag)
    : IRequest<List<BlogPostListItemDto>>;

public sealed record GetBlogPostQuery(Guid Id) : IRequest<Result<BlogPostDto>>;
public sealed record GetBlogPostBySlugQuery(string Slug) : IRequest<Result<BlogPostDto>>;

// ── Commands ───────────────────────────────────────────────

public sealed record CreateBlogPostCommand(CreateBlogPostRequest Request, ClaimsPrincipal User)
    : IRequest<Result<BlogPostDto>>;

public sealed record UpdateBlogPostCommand(Guid Id, UpdateBlogPostRequest Request)
    : IRequest<Result<BlogPostDto>>;

public sealed record PublishBlogPostCommand(Guid Id) : IRequest<Result<BlogPostDto>>;
public sealed record UnpublishBlogPostCommand(Guid Id) : IRequest<Result<BlogPostDto>>;
public sealed record ArchiveBlogPostCommand(Guid Id) : IRequest<Result<BlogPostDto>>;
public sealed record DeleteBlogPostCommand(Guid Id) : IRequest<Result<MessageResponse>>;

// ── Handlers ───────────────────────────────────────────────

internal sealed class ListBlogPostsHandler(ApplicationDbContext db)
    : IRequestHandler<ListBlogPostsQuery, List<BlogPostListItemDto>>
{
    public async Task<List<BlogPostListItemDto>> Handle(
        ListBlogPostsQuery request, CancellationToken ct)
    {
        var query = db.Set<BlogPost>().AsNoTracking();

        if (request.PublishedOnly)
            query = query.Where(b => b.Status == PageStatus.Published);

        if (!string.IsNullOrEmpty(request.Tag))
            query = query.Where(b => b.Tags != null && b.Tags.Contains(request.Tag));

        return await query
            .OrderByDescending(b => b.PublishedAt ?? b.CreatedAt)
            .Take(100)
            .Select(b => new BlogPostListItemDto(
                b.Id, b.Title, b.Slug, b.Excerpt,
                b.FeaturedImageUrl, b.Status.ToString(),
                b.AuthorName, b.PublishedAt, b.Tags))
            .ToListAsync(ct);
    }
}

internal sealed class GetBlogPostHandler(ApplicationDbContext db)
    : IRequestHandler<GetBlogPostQuery, Result<BlogPostDto>>
{
    public async Task<Result<BlogPostDto>> Handle(GetBlogPostQuery request, CancellationToken ct)
    {
        var post = await db.Set<BlogPost>().AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.Id, ct);

        return post is null
            ? Result<BlogPostDto>.Failure(Error.NotFound("BlogPost", request.Id))
            : Result<BlogPostDto>.Success(BlogMapper.MapToDto(post));
    }
}

internal sealed class GetBlogPostBySlugHandler(ApplicationDbContext db)
    : IRequestHandler<GetBlogPostBySlugQuery, Result<BlogPostDto>>
{
    public async Task<Result<BlogPostDto>> Handle(GetBlogPostBySlugQuery request, CancellationToken ct)
    {
        var slug = request.Slug.ToLowerInvariant();
        var post = await db.Set<BlogPost>().AsNoTracking()
            .FirstOrDefaultAsync(b => b.Slug == slug && b.Status == PageStatus.Published, ct);

        return post is null
            ? Result<BlogPostDto>.Failure(Error.NotFound("BlogPost", request.Slug))
            : Result<BlogPostDto>.Success(BlogMapper.MapToDto(post));
    }
}

internal sealed class CreateBlogPostHandler(ApplicationDbContext db)
    : IRequestHandler<CreateBlogPostCommand, Result<BlogPostDto>>
{
    public async Task<Result<BlogPostDto>> Handle(CreateBlogPostCommand request, CancellationToken ct)
    {
        var r = request.Request;
        var slug = r.Slug.ToLowerInvariant();

        var exists = await db.Set<BlogPost>().AnyAsync(b => b.Slug == slug, ct);
        if (exists)
            return Result<BlogPostDto>.Failure(Error.Conflict($"A blog post with slug '{slug}' already exists."));

        var userId = Guid.Parse(request.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var userName = request.User.FindFirstValue(ClaimTypes.Name) ?? "Unknown";

        var post = BlogPost.Create(r.Title, r.Slug, r.Excerpt, r.Body,
            userId, userName, r.FeaturedImageUrl, r.MetaDescription, r.Tags);

        db.Set<BlogPost>().Add(post);
        await db.SaveChangesAsync(ct);

        return Result<BlogPostDto>.Success(BlogMapper.MapToDto(post));
    }
}

internal sealed class UpdateBlogPostHandler(ApplicationDbContext db)
    : IRequestHandler<UpdateBlogPostCommand, Result<BlogPostDto>>
{
    public async Task<Result<BlogPostDto>> Handle(UpdateBlogPostCommand request, CancellationToken ct)
    {
        var post = await db.Set<BlogPost>().FindAsync([request.Id], ct);
        if (post is null)
            return Result<BlogPostDto>.Failure(Error.NotFound("BlogPost", request.Id));

        var r = request.Request;
        var slug = r.Slug.ToLowerInvariant();

        var conflict = await db.Set<BlogPost>()
            .AnyAsync(b => b.Slug == slug && b.Id != request.Id, ct);
        if (conflict)
            return Result<BlogPostDto>.Failure(Error.Conflict($"A blog post with slug '{slug}' already exists."));

        post.Update(r.Title, r.Slug, r.Excerpt, r.Body,
            r.FeaturedImageUrl, r.MetaDescription, r.Tags);
        await db.SaveChangesAsync(ct);

        return Result<BlogPostDto>.Success(BlogMapper.MapToDto(post));
    }
}

internal sealed class PublishBlogPostHandler(ApplicationDbContext db)
    : IRequestHandler<PublishBlogPostCommand, Result<BlogPostDto>>
{
    public async Task<Result<BlogPostDto>> Handle(PublishBlogPostCommand request, CancellationToken ct)
    {
        var post = await db.Set<BlogPost>().FindAsync([request.Id], ct);
        if (post is null)
            return Result<BlogPostDto>.Failure(Error.NotFound("BlogPost", request.Id));

        post.Publish();
        await db.SaveChangesAsync(ct);

        return Result<BlogPostDto>.Success(BlogMapper.MapToDto(post));
    }
}

internal sealed class UnpublishBlogPostHandler(ApplicationDbContext db)
    : IRequestHandler<UnpublishBlogPostCommand, Result<BlogPostDto>>
{
    public async Task<Result<BlogPostDto>> Handle(UnpublishBlogPostCommand request, CancellationToken ct)
    {
        var post = await db.Set<BlogPost>().FindAsync([request.Id], ct);
        if (post is null)
            return Result<BlogPostDto>.Failure(Error.NotFound("BlogPost", request.Id));

        post.Unpublish();
        await db.SaveChangesAsync(ct);

        return Result<BlogPostDto>.Success(BlogMapper.MapToDto(post));
    }
}

internal sealed class ArchiveBlogPostHandler(ApplicationDbContext db)
    : IRequestHandler<ArchiveBlogPostCommand, Result<BlogPostDto>>
{
    public async Task<Result<BlogPostDto>> Handle(ArchiveBlogPostCommand request, CancellationToken ct)
    {
        var post = await db.Set<BlogPost>().FindAsync([request.Id], ct);
        if (post is null)
            return Result<BlogPostDto>.Failure(Error.NotFound("BlogPost", request.Id));

        post.Archive();
        await db.SaveChangesAsync(ct);

        return Result<BlogPostDto>.Success(BlogMapper.MapToDto(post));
    }
}

internal sealed class DeleteBlogPostHandler(ApplicationDbContext db)
    : IRequestHandler<DeleteBlogPostCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(DeleteBlogPostCommand request, CancellationToken ct)
    {
        var post = await db.Set<BlogPost>().FindAsync([request.Id], ct);
        if (post is null)
            return Result<MessageResponse>.Failure(Error.NotFound("BlogPost", request.Id));

        db.Set<BlogPost>().Remove(post);
        await db.SaveChangesAsync(ct);

        return Result<MessageResponse>.Success(new MessageResponse("Blog post deleted."));
    }
}

// ── Mapper ─────────────────────────────────────────────────

internal static class BlogMapper
{
    public static BlogPostDto MapToDto(BlogPost b)
        => new(b.Id, b.Title, b.Slug, b.Excerpt, b.Body,
               b.FeaturedImageUrl, b.MetaDescription, b.Status.ToString(),
               b.AuthorId, b.AuthorName, b.PublishedAt, b.Tags, b.CreatedAt);
}
