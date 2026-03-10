using FAME.Infrastructure.Persistence;
using FAME.Modules.Ambassador.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FAME.Modules.Ambassador.Features.Conversions;

// ── Queries ────────────────────────────────────────────────

public sealed record ListConversionsQuery(Guid? ReferralCodeId, string? Status)
    : IRequest<List<ReferralConversionDto>>;

public sealed record GetConversionQuery(Guid Id) : IRequest<Result<ReferralConversionDto>>;

// ── Commands ───────────────────────────────────────────────

public sealed record CreateConversionCommand(CreateConversionRequest Request)
    : IRequest<Result<ReferralConversionDto>>;

public sealed record QualifyConversionCommand(Guid Id) : IRequest<Result<ReferralConversionDto>>;
public sealed record RejectConversionCommand(Guid Id) : IRequest<Result<ReferralConversionDto>>;

// ── Handlers ───────────────────────────────────────────────

internal sealed class ListConversionsHandler(ApplicationDbContext db)
    : IRequestHandler<ListConversionsQuery, List<ReferralConversionDto>>
{
    public async Task<List<ReferralConversionDto>> Handle(
        ListConversionsQuery request, CancellationToken ct)
    {
        var query = db.Set<ReferralConversion>().AsNoTracking();

        if (request.ReferralCodeId.HasValue)
            query = query.Where(c => c.ReferralCodeId == request.ReferralCodeId.Value);

        if (!string.IsNullOrEmpty(request.Status) &&
            Enum.TryParse<ConversionStatus>(request.Status, true, out var status))
            query = query.Where(c => c.Status == status);

        return await query
            .OrderByDescending(c => c.ConvertedAt)
            .Take(200)
            .Select(c => ConversionMapper.MapToDto(c))
            .ToListAsync(ct);
    }
}

internal sealed class GetConversionHandler(ApplicationDbContext db)
    : IRequestHandler<GetConversionQuery, Result<ReferralConversionDto>>
{
    public async Task<Result<ReferralConversionDto>> Handle(
        GetConversionQuery request, CancellationToken ct)
    {
        var conversion = await db.Set<ReferralConversion>().AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Id, ct);

        return conversion is null
            ? Result<ReferralConversionDto>.Failure(Error.NotFound("ReferralConversion", request.Id))
            : Result<ReferralConversionDto>.Success(ConversionMapper.MapToDto(conversion));
    }
}

internal sealed class CreateConversionHandler(ApplicationDbContext db)
    : IRequestHandler<CreateConversionCommand, Result<ReferralConversionDto>>
{
    public async Task<Result<ReferralConversionDto>> Handle(
        CreateConversionCommand request, CancellationToken ct)
    {
        var r = request.Request;
        var upper = r.ReferralCode.ToUpperInvariant();

        var referralCode = await db.Set<ReferralCode>()
            .FirstOrDefaultAsync(c => c.Code == upper && c.Status == ReferralCodeStatus.Active, ct);

        if (referralCode is null)
            return Result<ReferralConversionDto>.Failure(
                Error.NotFound("ReferralCode", r.ReferralCode));

        var conversion = ReferralConversion.Create(
            referralCode.Id, r.ReferredUserId,
            r.ReferredUserEmail, r.OrderAmount, r.Notes);

        referralCode.RecordConversion();

        db.Set<ReferralConversion>().Add(conversion);

        // Auto-create commission
        var commissionAmount = r.OrderAmount * (referralCode.CommissionPercentage / 100m);
        var commission = Commission.Create(
            referralCode.AmbassadorUserId, conversion.Id, commissionAmount);
        db.Set<Commission>().Add(commission);

        await db.SaveChangesAsync(ct);

        return Result<ReferralConversionDto>.Success(ConversionMapper.MapToDto(conversion));
    }
}

internal sealed class QualifyConversionHandler(ApplicationDbContext db)
    : IRequestHandler<QualifyConversionCommand, Result<ReferralConversionDto>>
{
    public async Task<Result<ReferralConversionDto>> Handle(
        QualifyConversionCommand request, CancellationToken ct)
    {
        var conversion = await db.Set<ReferralConversion>().FindAsync([request.Id], ct);
        if (conversion is null)
            return Result<ReferralConversionDto>.Failure(
                Error.NotFound("ReferralConversion", request.Id));

        conversion.Qualify();
        await db.SaveChangesAsync(ct);

        return Result<ReferralConversionDto>.Success(ConversionMapper.MapToDto(conversion));
    }
}

internal sealed class RejectConversionHandler(ApplicationDbContext db)
    : IRequestHandler<RejectConversionCommand, Result<ReferralConversionDto>>
{
    public async Task<Result<ReferralConversionDto>> Handle(
        RejectConversionCommand request, CancellationToken ct)
    {
        var conversion = await db.Set<ReferralConversion>().FindAsync([request.Id], ct);
        if (conversion is null)
            return Result<ReferralConversionDto>.Failure(
                Error.NotFound("ReferralConversion", request.Id));

        conversion.Reject();

        // Cancel associated commission
        var commission = await db.Set<Commission>()
            .FirstOrDefaultAsync(c => c.ReferralConversionId == request.Id, ct);
        commission?.Cancel();

        await db.SaveChangesAsync(ct);

        return Result<ReferralConversionDto>.Success(ConversionMapper.MapToDto(conversion));
    }
}

// ── Mapper ─────────────────────────────────────────────────

internal static class ConversionMapper
{
    public static ReferralConversionDto MapToDto(ReferralConversion c)
        => new(c.Id, c.ReferralCodeId, c.ReferredUserId,
               c.ReferredUserEmail, c.OrderAmount,
               c.Status.ToString(), c.ConvertedAt, c.Notes);
}
