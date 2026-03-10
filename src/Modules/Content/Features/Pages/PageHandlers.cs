using FAME.Infrastructure.Persistence;
using FAME.Modules.Content.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Content.Features.Pages;

// ── Queries ────────────────────────────────────────────────

public sealed record ListPagesQuery(bool PublishedOnly) : IRequest<List<CmsPageDto>>;
public sealed record GetPageQuery(Guid Id) : IRequest<Result<CmsPageDto>>;
public sealed record GetPageBySlugQuery(string Slug) : IRequest<Result<CmsPageDto>>;

// ── Commands ───────────────────────────────────────────────

public sealed record CreatePageCommand(CreatePageRequest Request)
    : IRequest<Result<CmsPageDto>>;

public sealed record UpdatePageCommand(Guid Id, UpdatePageRequest Request)
    : IRequest<Result<CmsPageDto>>;

public sealed record PublishPageCommand(Guid Id) : IRequest<Result<CmsPageDto>>;
public sealed record UnpublishPageCommand(Guid Id) : IRequest<Result<CmsPageDto>>;
public sealed record ArchivePageCommand(Guid Id) : IRequest<Result<CmsPageDto>>;
public sealed record DeletePageCommand(Guid Id) : IRequest<Result<MessageResponse>>;

// ── Handlers ───────────────────────────────────────────────

internal sealed class ListPagesHandler(ApplicationDbContext db)
    : IRequestHandler<ListPagesQuery, List<CmsPageDto>>
{
    public async Task<List<CmsPageDto>> Handle(
        ListPagesQuery request, CancellationToken ct)
    {
        var query = db.Set<CmsPage>().AsNoTracking();

        if (request.PublishedOnly)
            query = query.Where(p => p.Status == PageStatus.Published);

        return await query
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.Title)
            .Take(200)
            .Select(p => PageMapper.MapToDto(p))
            .ToListAsync(ct);
    }
}

internal sealed class GetPageHandler(ApplicationDbContext db)
    : IRequestHandler<GetPageQuery, Result<CmsPageDto>>
{
    public async Task<Result<CmsPageDto>> Handle(GetPageQuery request, CancellationToken ct)
    {
        var page = await db.Set<CmsPage>().AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Id, ct);

        return page is null
            ? Result<CmsPageDto>.Failure(Error.NotFound("CmsPage", request.Id))
            : Result<CmsPageDto>.Success(PageMapper.MapToDto(page));
    }
}

internal sealed class GetPageBySlugHandler(ApplicationDbContext db)
    : IRequestHandler<GetPageBySlugQuery, Result<CmsPageDto>>
{
    public async Task<Result<CmsPageDto>> Handle(GetPageBySlugQuery request, CancellationToken ct)
    {
        var slug = request.Slug.ToLowerInvariant();
        var page = await db.Set<CmsPage>().AsNoTracking()
            .FirstOrDefaultAsync(p => p.Slug == slug && p.Status == PageStatus.Published, ct);

        return page is null
            ? Result<CmsPageDto>.Failure(Error.NotFound("CmsPage", request.Slug))
            : Result<CmsPageDto>.Success(PageMapper.MapToDto(page));
    }
}

internal sealed class CreatePageHandler(ApplicationDbContext db)
    : IRequestHandler<CreatePageCommand, Result<CmsPageDto>>
{
    public async Task<Result<CmsPageDto>> Handle(CreatePageCommand request, CancellationToken ct)
    {
        var r = request.Request;
        var slug = r.Slug.ToLowerInvariant();

        var exists = await db.Set<CmsPage>().AnyAsync(p => p.Slug == slug, ct);
        if (exists)
            return Result<CmsPageDto>.Failure(Error.Conflict($"A page with slug '{slug}' already exists."));

        var page = CmsPage.Create(r.Title, r.Slug, r.Body, r.MetaDescription, r.SortOrder);
        db.Set<CmsPage>().Add(page);
        await db.SaveChangesAsync(ct);

        return Result<CmsPageDto>.Success(PageMapper.MapToDto(page));
    }
}

internal sealed class UpdatePageHandler(ApplicationDbContext db)
    : IRequestHandler<UpdatePageCommand, Result<CmsPageDto>>
{
    public async Task<Result<CmsPageDto>> Handle(UpdatePageCommand request, CancellationToken ct)
    {
        var page = await db.Set<CmsPage>().FindAsync([request.Id], ct);
        if (page is null)
            return Result<CmsPageDto>.Failure(Error.NotFound("CmsPage", request.Id));

        var r = request.Request;
        var slug = r.Slug.ToLowerInvariant();

        var conflict = await db.Set<CmsPage>()
            .AnyAsync(p => p.Slug == slug && p.Id != request.Id, ct);
        if (conflict)
            return Result<CmsPageDto>.Failure(Error.Conflict($"A page with slug '{slug}' already exists."));

        page.Update(r.Title, r.Slug, r.Body, r.MetaDescription, r.SortOrder);
        await db.SaveChangesAsync(ct);

        return Result<CmsPageDto>.Success(PageMapper.MapToDto(page));
    }
}

internal sealed class PublishPageHandler(ApplicationDbContext db)
    : IRequestHandler<PublishPageCommand, Result<CmsPageDto>>
{
    public async Task<Result<CmsPageDto>> Handle(PublishPageCommand request, CancellationToken ct)
    {
        var page = await db.Set<CmsPage>().FindAsync([request.Id], ct);
        if (page is null)
            return Result<CmsPageDto>.Failure(Error.NotFound("CmsPage", request.Id));

        page.Publish();
        await db.SaveChangesAsync(ct);

        return Result<CmsPageDto>.Success(PageMapper.MapToDto(page));
    }
}

internal sealed class UnpublishPageHandler(ApplicationDbContext db)
    : IRequestHandler<UnpublishPageCommand, Result<CmsPageDto>>
{
    public async Task<Result<CmsPageDto>> Handle(UnpublishPageCommand request, CancellationToken ct)
    {
        var page = await db.Set<CmsPage>().FindAsync([request.Id], ct);
        if (page is null)
            return Result<CmsPageDto>.Failure(Error.NotFound("CmsPage", request.Id));

        page.Unpublish();
        await db.SaveChangesAsync(ct);

        return Result<CmsPageDto>.Success(PageMapper.MapToDto(page));
    }
}

internal sealed class ArchivePageHandler(ApplicationDbContext db)
    : IRequestHandler<ArchivePageCommand, Result<CmsPageDto>>
{
    public async Task<Result<CmsPageDto>> Handle(ArchivePageCommand request, CancellationToken ct)
    {
        var page = await db.Set<CmsPage>().FindAsync([request.Id], ct);
        if (page is null)
            return Result<CmsPageDto>.Failure(Error.NotFound("CmsPage", request.Id));

        page.Archive();
        await db.SaveChangesAsync(ct);

        return Result<CmsPageDto>.Success(PageMapper.MapToDto(page));
    }
}

internal sealed class DeletePageHandler(ApplicationDbContext db)
    : IRequestHandler<DeletePageCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(DeletePageCommand request, CancellationToken ct)
    {
        var page = await db.Set<CmsPage>().FindAsync([request.Id], ct);
        if (page is null)
            return Result<MessageResponse>.Failure(Error.NotFound("CmsPage", request.Id));

        db.Set<CmsPage>().Remove(page);
        await db.SaveChangesAsync(ct);

        return Result<MessageResponse>.Success(new MessageResponse("Page deleted."));
    }
}

// ── Mapper ─────────────────────────────────────────────────

internal static class PageMapper
{
    public static CmsPageDto MapToDto(CmsPage p)
        => new(p.Id, p.Title, p.Slug, p.Body, p.MetaDescription,
               p.Status.ToString(), p.SortOrder, p.CreatedAt);
}
