using FAME.Infrastructure.Persistence;
using FAME.Modules.Content.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Content.Features.Faqs;

// ── Queries ────────────────────────────────────────────────

public sealed record ListFaqsQuery(bool PublishedOnly, string? Category)
    : IRequest<List<FaqDto>>;

public sealed record GetFaqQuery(Guid Id) : IRequest<Result<FaqDto>>;

// ── Commands ───────────────────────────────────────────────

public sealed record CreateFaqCommand(CreateFaqRequest Request)
    : IRequest<Result<FaqDto>>;

public sealed record UpdateFaqCommand(Guid Id, UpdateFaqRequest Request)
    : IRequest<Result<FaqDto>>;

public sealed record PublishFaqCommand(Guid Id) : IRequest<Result<FaqDto>>;
public sealed record UnpublishFaqCommand(Guid Id) : IRequest<Result<FaqDto>>;
public sealed record DeleteFaqCommand(Guid Id) : IRequest<Result<MessageResponse>>;

// ── Handlers ───────────────────────────────────────────────

internal sealed class ListFaqsHandler(ApplicationDbContext db)
    : IRequestHandler<ListFaqsQuery, List<FaqDto>>
{
    public async Task<List<FaqDto>> Handle(ListFaqsQuery request, CancellationToken ct)
    {
        var query = db.Set<Faq>().AsNoTracking();

        if (request.PublishedOnly)
            query = query.Where(f => f.IsPublished);

        if (!string.IsNullOrEmpty(request.Category))
            query = query.Where(f => f.Category == request.Category);

        return await query
            .OrderBy(f => f.Category)
            .ThenBy(f => f.SortOrder)
            .Take(500)
            .Select(f => FaqMapper.MapToDto(f))
            .ToListAsync(ct);
    }
}

internal sealed class GetFaqHandler(ApplicationDbContext db)
    : IRequestHandler<GetFaqQuery, Result<FaqDto>>
{
    public async Task<Result<FaqDto>> Handle(GetFaqQuery request, CancellationToken ct)
    {
        var faq = await db.Set<Faq>().AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == request.Id, ct);

        return faq is null
            ? Result<FaqDto>.Failure(Error.NotFound("Faq", request.Id))
            : Result<FaqDto>.Success(FaqMapper.MapToDto(faq));
    }
}

internal sealed class CreateFaqHandler(ApplicationDbContext db)
    : IRequestHandler<CreateFaqCommand, Result<FaqDto>>
{
    public async Task<Result<FaqDto>> Handle(CreateFaqCommand request, CancellationToken ct)
    {
        var r = request.Request;
        var faq = Faq.Create(r.Question, r.Answer, r.Category, r.SortOrder);

        db.Set<Faq>().Add(faq);
        await db.SaveChangesAsync(ct);

        return Result<FaqDto>.Success(FaqMapper.MapToDto(faq));
    }
}

internal sealed class UpdateFaqHandler(ApplicationDbContext db)
    : IRequestHandler<UpdateFaqCommand, Result<FaqDto>>
{
    public async Task<Result<FaqDto>> Handle(UpdateFaqCommand request, CancellationToken ct)
    {
        var faq = await db.Set<Faq>().FindAsync([request.Id], ct);
        if (faq is null)
            return Result<FaqDto>.Failure(Error.NotFound("Faq", request.Id));

        var r = request.Request;
        faq.Update(r.Question, r.Answer, r.Category, r.SortOrder);
        await db.SaveChangesAsync(ct);

        return Result<FaqDto>.Success(FaqMapper.MapToDto(faq));
    }
}

internal sealed class PublishFaqHandler(ApplicationDbContext db)
    : IRequestHandler<PublishFaqCommand, Result<FaqDto>>
{
    public async Task<Result<FaqDto>> Handle(PublishFaqCommand request, CancellationToken ct)
    {
        var faq = await db.Set<Faq>().FindAsync([request.Id], ct);
        if (faq is null)
            return Result<FaqDto>.Failure(Error.NotFound("Faq", request.Id));

        faq.Publish();
        await db.SaveChangesAsync(ct);

        return Result<FaqDto>.Success(FaqMapper.MapToDto(faq));
    }
}

internal sealed class UnpublishFaqHandler(ApplicationDbContext db)
    : IRequestHandler<UnpublishFaqCommand, Result<FaqDto>>
{
    public async Task<Result<FaqDto>> Handle(UnpublishFaqCommand request, CancellationToken ct)
    {
        var faq = await db.Set<Faq>().FindAsync([request.Id], ct);
        if (faq is null)
            return Result<FaqDto>.Failure(Error.NotFound("Faq", request.Id));

        faq.Unpublish();
        await db.SaveChangesAsync(ct);

        return Result<FaqDto>.Success(FaqMapper.MapToDto(faq));
    }
}

internal sealed class DeleteFaqHandler(ApplicationDbContext db)
    : IRequestHandler<DeleteFaqCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(DeleteFaqCommand request, CancellationToken ct)
    {
        var faq = await db.Set<Faq>().FindAsync([request.Id], ct);
        if (faq is null)
            return Result<MessageResponse>.Failure(Error.NotFound("Faq", request.Id));

        db.Set<Faq>().Remove(faq);
        await db.SaveChangesAsync(ct);

        return Result<MessageResponse>.Success(new MessageResponse("FAQ deleted."));
    }
}

// ── Mapper ─────────────────────────────────────────────────

internal static class FaqMapper
{
    public static FaqDto MapToDto(Faq f)
        => new(f.Id, f.Question, f.Answer, f.Category, f.SortOrder, f.IsPublished);
}
