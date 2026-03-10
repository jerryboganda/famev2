using FAME.Infrastructure.Persistence;
using FAME.Modules.Certificate.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static FAME.Modules.Certificate.Features.Certificates.CertificateMapper;

namespace FAME.Modules.Certificate.Features.Certificates;

// ── Queries ────────────────────────────────────────────────

public sealed record ListMyCertificatesQuery(Guid StudentId)
    : IRequest<List<IssuedCertificateDto>>;

public sealed record GetCertificateQuery(Guid Id) : IRequest<Result<IssuedCertificateDto>>;

public sealed record VerifyCertificateQuery(string Code) : IRequest<VerifyCertificateResult>;

public sealed record ListAllCertificatesQuery(Guid? StudentId, int PageSize, int Skip)
    : IRequest<List<IssuedCertificateDto>>;

// ── Commands ───────────────────────────────────────────────

public sealed record IssueCertificateCommand(IssueCertificateRequest Request)
    : IRequest<Result<IssuedCertificateDto>>;

public sealed record RevokeCertificateCommand(Guid Id, string Reason)
    : IRequest<Result<IssuedCertificateDto>>;

// ── Handlers ───────────────────────────────────────────────

internal sealed class ListMyCertificatesHandler(ApplicationDbContext db)
    : IRequestHandler<ListMyCertificatesQuery, List<IssuedCertificateDto>>
{
    public async Task<List<IssuedCertificateDto>> Handle(
        ListMyCertificatesQuery request, CancellationToken ct)
    {
        return await db.Set<IssuedCertificate>()
            .AsNoTracking()
            .Include(c => c.Template)
            .Where(c => c.StudentId == request.StudentId)
            .OrderByDescending(c => c.IssuedAt)
            .Select(c => MapToDto(c))
            .ToListAsync(ct);
    }
}

internal sealed class GetCertificateHandler(ApplicationDbContext db)
    : IRequestHandler<GetCertificateQuery, Result<IssuedCertificateDto>>
{
    public async Task<Result<IssuedCertificateDto>> Handle(
        GetCertificateQuery request, CancellationToken ct)
    {
        var cert = await db.Set<IssuedCertificate>()
            .AsNoTracking()
            .Include(c => c.Template)
            .FirstOrDefaultAsync(c => c.Id == request.Id, ct);

        return cert is null
            ? Result<IssuedCertificateDto>.Failure(Error.NotFound("IssuedCertificate", request.Id))
            : Result<IssuedCertificateDto>.Success(MapToDto(cert));
    }
}

internal sealed class VerifyCertificateHandler(ApplicationDbContext db)
    : IRequestHandler<VerifyCertificateQuery, VerifyCertificateResult>
{
    public async Task<VerifyCertificateResult> Handle(
        VerifyCertificateQuery request, CancellationToken ct)
    {
        var cert = await db.Set<IssuedCertificate>()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.VerificationCode == request.Code, ct);

        if (cert is null)
            return new VerifyCertificateResult(
                false, request.Code, null, null, null, null, null, null, null,
                "Certificate not found.");

        return new VerifyCertificateResult(
            cert.IsValid, cert.VerificationCode, cert.StudentName,
            cert.CourseName, cert.ExamTrackName, cert.ScorePercentage,
            cert.IssuedAt, cert.ExpiresAt, cert.Status.ToString(),
            cert.IsValid ? "Certificate is valid." : $"Certificate is {cert.Status}.");
    }
}

internal sealed class ListAllCertificatesHandler(ApplicationDbContext db)
    : IRequestHandler<ListAllCertificatesQuery, List<IssuedCertificateDto>>
{
    public async Task<List<IssuedCertificateDto>> Handle(
        ListAllCertificatesQuery request, CancellationToken ct)
    {
        var query = db.Set<IssuedCertificate>()
            .AsNoTracking()
            .Include(c => c.Template)
            .AsQueryable();

        if (request.StudentId.HasValue)
            query = query.Where(c => c.StudentId == request.StudentId.Value);

        return await query
            .OrderByDescending(c => c.IssuedAt)
            .Skip(request.Skip)
            .Take(request.PageSize)
            .Select(c => MapToDto(c))
            .ToListAsync(ct);
    }
}

internal sealed class IssueCertificateHandler(ApplicationDbContext db)
    : IRequestHandler<IssueCertificateCommand, Result<IssuedCertificateDto>>
{
    public async Task<Result<IssuedCertificateDto>> Handle(
        IssueCertificateCommand command, CancellationToken ct)
    {
        var req = command.Request;

        var template = await db.Set<CertificateTemplate>()
            .FirstOrDefaultAsync(t => t.Id == req.TemplateId, ct);

        if (template is null)
            return Result<IssuedCertificateDto>.Failure(
                Error.NotFound("CertificateTemplate", req.TemplateId));

        if (!template.IsActive)
            return Result<IssuedCertificateDto>.Failure(
                Error.Validation("Cannot issue certificate with an inactive template."));

        var cert = IssuedCertificate.Issue(
            req.StudentId, req.TemplateId,
            req.StudentName, req.CourseName,
            req.ExamTrackName, req.ScorePercentage,
            req.ExpiresAt);

        db.Set<IssuedCertificate>().Add(cert);
        await db.SaveChangesAsync(ct);

        // Reload with template for DTO
        await db.Entry(cert).Reference(c => c.Template).LoadAsync(ct);
        return Result<IssuedCertificateDto>.Success(MapToDto(cert));
    }
}

internal sealed class RevokeCertificateHandler(ApplicationDbContext db)
    : IRequestHandler<RevokeCertificateCommand, Result<IssuedCertificateDto>>
{
    public async Task<Result<IssuedCertificateDto>> Handle(
        RevokeCertificateCommand command, CancellationToken ct)
    {
        var cert = await db.Set<IssuedCertificate>()
            .Include(c => c.Template)
            .FirstOrDefaultAsync(c => c.Id == command.Id, ct);

        if (cert is null)
            return Result<IssuedCertificateDto>.Failure(
                Error.NotFound("IssuedCertificate", command.Id));

        cert.Revoke(command.Reason);
        await db.SaveChangesAsync(ct);
        return Result<IssuedCertificateDto>.Success(MapToDto(cert));
    }
}

internal static class CertificateMapper
{
    public static IssuedCertificateDto MapToDto(IssuedCertificate c) => new(
        c.Id, c.StudentId, c.StudentName, c.CourseName,
        c.ExamTrackName, c.ScorePercentage, c.VerificationCode,
        c.Status.ToString(), c.IsValid, c.IssuedAt, c.ExpiresAt,
        c.PdfUrl, c.Template?.Name);
}
