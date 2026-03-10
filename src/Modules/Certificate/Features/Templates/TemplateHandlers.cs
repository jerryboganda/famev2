using FAME.Infrastructure.Persistence;
using FAME.Modules.Certificate.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static FAME.Modules.Certificate.Features.Templates.TemplateMapper;

namespace FAME.Modules.Certificate.Features.Templates;

// ── Queries ────────────────────────────────────────────────

public sealed record ListTemplatesQuery(bool IncludeInactive) : IRequest<List<CertificateTemplateDto>>;
public sealed record GetTemplateQuery(Guid Id) : IRequest<Result<CertificateTemplateDto>>;

// ── Commands ───────────────────────────────────────────────

public sealed record CreateTemplateCommand(CreateTemplateRequest Request)
    : IRequest<Result<CertificateTemplateDto>>;

public sealed record UpdateTemplateCommand(Guid Id, UpdateTemplateRequest Request)
    : IRequest<Result<CertificateTemplateDto>>;

public sealed record ActivateTemplateCommand(Guid Id) : IRequest<Result<CertificateTemplateDto>>;
public sealed record DeactivateTemplateCommand(Guid Id) : IRequest<Result<CertificateTemplateDto>>;
public sealed record DeleteTemplateCommand(Guid Id) : IRequest<Result<MessageResponse>>;

// ── Handlers ───────────────────────────────────────────────

internal sealed class ListTemplatesHandler(ApplicationDbContext db)
    : IRequestHandler<ListTemplatesQuery, List<CertificateTemplateDto>>
{
    public async Task<List<CertificateTemplateDto>> Handle(
        ListTemplatesQuery request, CancellationToken ct)
    {
        var query = db.Set<CertificateTemplate>().AsNoTracking();
        if (!request.IncludeInactive)
            query = query.Where(t => t.IsActive);

        return await query
            .OrderBy(t => t.Name)
            .Select(t => MapToDto(t))
            .ToListAsync(ct);
    }
}

internal sealed class GetTemplateHandler(ApplicationDbContext db)
    : IRequestHandler<GetTemplateQuery, Result<CertificateTemplateDto>>
{
    public async Task<Result<CertificateTemplateDto>> Handle(
        GetTemplateQuery request, CancellationToken ct)
    {
        var template = await db.Set<CertificateTemplate>()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.Id, ct);

        return template is null
            ? Result<CertificateTemplateDto>.Failure(Error.NotFound("CertificateTemplate", request.Id))
            : Result<CertificateTemplateDto>.Success(MapToDto(template));
    }
}

internal sealed class CreateTemplateHandler(ApplicationDbContext db)
    : IRequestHandler<CreateTemplateCommand, Result<CertificateTemplateDto>>
{
    public async Task<Result<CertificateTemplateDto>> Handle(
        CreateTemplateCommand command, CancellationToken ct)
    {
        var req = command.Request;
        var template = CertificateTemplate.Create(
            req.Name, req.TemplateHtml, req.Description,
            req.BackgroundImageUrl, req.ExamTrackId);

        db.Set<CertificateTemplate>().Add(template);
        await db.SaveChangesAsync(ct);
        return Result<CertificateTemplateDto>.Success(MapToDto(template));
    }
}

internal sealed class UpdateTemplateHandler(ApplicationDbContext db)
    : IRequestHandler<UpdateTemplateCommand, Result<CertificateTemplateDto>>
{
    public async Task<Result<CertificateTemplateDto>> Handle(
        UpdateTemplateCommand command, CancellationToken ct)
    {
        var template = await db.Set<CertificateTemplate>()
            .FirstOrDefaultAsync(t => t.Id == command.Id, ct);

        if (template is null)
            return Result<CertificateTemplateDto>.Failure(Error.NotFound("CertificateTemplate", command.Id));

        var req = command.Request;
        template.Update(req.Name, req.TemplateHtml, req.Description,
            req.BackgroundImageUrl, req.ExamTrackId);

        await db.SaveChangesAsync(ct);
        return Result<CertificateTemplateDto>.Success(MapToDto(template));
    }
}

internal sealed class ActivateTemplateHandler(ApplicationDbContext db)
    : IRequestHandler<ActivateTemplateCommand, Result<CertificateTemplateDto>>
{
    public async Task<Result<CertificateTemplateDto>> Handle(
        ActivateTemplateCommand request, CancellationToken ct)
    {
        var template = await db.Set<CertificateTemplate>()
            .FirstOrDefaultAsync(t => t.Id == request.Id, ct);

        if (template is null)
            return Result<CertificateTemplateDto>.Failure(Error.NotFound("CertificateTemplate", request.Id));

        template.Activate();
        await db.SaveChangesAsync(ct);
        return Result<CertificateTemplateDto>.Success(MapToDto(template));
    }
}

internal sealed class DeactivateTemplateHandler(ApplicationDbContext db)
    : IRequestHandler<DeactivateTemplateCommand, Result<CertificateTemplateDto>>
{
    public async Task<Result<CertificateTemplateDto>> Handle(
        DeactivateTemplateCommand request, CancellationToken ct)
    {
        var template = await db.Set<CertificateTemplate>()
            .FirstOrDefaultAsync(t => t.Id == request.Id, ct);

        if (template is null)
            return Result<CertificateTemplateDto>.Failure(Error.NotFound("CertificateTemplate", request.Id));

        template.Deactivate();
        await db.SaveChangesAsync(ct);
        return Result<CertificateTemplateDto>.Success(MapToDto(template));
    }
}

internal sealed class DeleteTemplateHandler(ApplicationDbContext db)
    : IRequestHandler<DeleteTemplateCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(
        DeleteTemplateCommand request, CancellationToken ct)
    {
        var template = await db.Set<CertificateTemplate>()
            .FirstOrDefaultAsync(t => t.Id == request.Id, ct);

        if (template is null)
            return Result<MessageResponse>.Failure(Error.NotFound("CertificateTemplate", request.Id));

        // Check if any certificates use this template
        var inUse = await db.Set<IssuedCertificate>()
            .AnyAsync(c => c.TemplateId == request.Id, ct);
        if (inUse)
            return Result<MessageResponse>.Failure(Error.Conflict(
                "Cannot delete template — certificates have been issued using it."));

        db.Set<CertificateTemplate>().Remove(template);
        await db.SaveChangesAsync(ct);
        return Result<MessageResponse>.Success(new MessageResponse("Template deleted."));
    }
}

internal static class TemplateMapper
{
    public static CertificateTemplateDto MapToDto(CertificateTemplate t) => new(
        t.Id, t.Name, t.Description, t.TemplateHtml,
        t.BackgroundImageUrl, t.IsActive, t.ExamTrackId, t.CreatedAt);
}
