using FAME.Infrastructure.Persistence;
using FAME.Modules.Ambassador.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FAME.Modules.Ambassador.Features.Commissions;

// ── Queries ────────────────────────────────────────────────

public sealed record ListMyCommissionsQuery(ClaimsPrincipal User) : IRequest<List<CommissionDto>>;
public sealed record ListAllCommissionsQuery(Guid? AmbassadorId, string? Status)
    : IRequest<List<CommissionDto>>;
public sealed record GetCommissionQuery(Guid Id) : IRequest<Result<CommissionDto>>;

// ── Commands ───────────────────────────────────────────────

public sealed record ApproveCommissionCommand(Guid Id) : IRequest<Result<CommissionDto>>;
public sealed record MarkCommissionPaidCommand(Guid Id, MarkCommissionPaidRequest Request)
    : IRequest<Result<CommissionDto>>;
public sealed record CancelCommissionCommand(Guid Id) : IRequest<Result<CommissionDto>>;

// ── Handlers ───────────────────────────────────────────────

internal sealed class ListMyCommissionsHandler(ApplicationDbContext db)
    : IRequestHandler<ListMyCommissionsQuery, List<CommissionDto>>
{
    public async Task<List<CommissionDto>> Handle(
        ListMyCommissionsQuery request, CancellationToken ct)
    {
        var userId = Guid.Parse(request.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return await db.Set<Commission>().AsNoTracking()
            .Where(c => c.AmbassadorUserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .Take(200)
            .Select(c => CommissionMapper.MapToDto(c))
            .ToListAsync(ct);
    }
}

internal sealed class ListAllCommissionsHandler(ApplicationDbContext db)
    : IRequestHandler<ListAllCommissionsQuery, List<CommissionDto>>
{
    public async Task<List<CommissionDto>> Handle(
        ListAllCommissionsQuery request, CancellationToken ct)
    {
        var query = db.Set<Commission>().AsNoTracking();

        if (request.AmbassadorId.HasValue)
            query = query.Where(c => c.AmbassadorUserId == request.AmbassadorId.Value);

        if (!string.IsNullOrEmpty(request.Status) &&
            Enum.TryParse<CommissionStatus>(request.Status, true, out var status))
            query = query.Where(c => c.Status == status);

        return await query
            .OrderByDescending(c => c.CreatedAt)
            .Take(200)
            .Select(c => CommissionMapper.MapToDto(c))
            .ToListAsync(ct);
    }
}

internal sealed class GetCommissionHandler(ApplicationDbContext db)
    : IRequestHandler<GetCommissionQuery, Result<CommissionDto>>
{
    public async Task<Result<CommissionDto>> Handle(
        GetCommissionQuery request, CancellationToken ct)
    {
        var commission = await db.Set<Commission>().AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Id, ct);

        return commission is null
            ? Result<CommissionDto>.Failure(Error.NotFound("Commission", request.Id))
            : Result<CommissionDto>.Success(CommissionMapper.MapToDto(commission));
    }
}

internal sealed class ApproveCommissionHandler(ApplicationDbContext db)
    : IRequestHandler<ApproveCommissionCommand, Result<CommissionDto>>
{
    public async Task<Result<CommissionDto>> Handle(
        ApproveCommissionCommand request, CancellationToken ct)
    {
        var commission = await db.Set<Commission>().FindAsync([request.Id], ct);
        if (commission is null)
            return Result<CommissionDto>.Failure(Error.NotFound("Commission", request.Id));

        commission.Approve();
        await db.SaveChangesAsync(ct);

        return Result<CommissionDto>.Success(CommissionMapper.MapToDto(commission));
    }
}

internal sealed class MarkCommissionPaidHandler(ApplicationDbContext db)
    : IRequestHandler<MarkCommissionPaidCommand, Result<CommissionDto>>
{
    public async Task<Result<CommissionDto>> Handle(
        MarkCommissionPaidCommand request, CancellationToken ct)
    {
        var commission = await db.Set<Commission>().FindAsync([request.Id], ct);
        if (commission is null)
            return Result<CommissionDto>.Failure(Error.NotFound("Commission", request.Id));

        commission.MarkPaid(request.Request.PaymentReference);
        await db.SaveChangesAsync(ct);

        return Result<CommissionDto>.Success(CommissionMapper.MapToDto(commission));
    }
}

internal sealed class CancelCommissionHandler(ApplicationDbContext db)
    : IRequestHandler<CancelCommissionCommand, Result<CommissionDto>>
{
    public async Task<Result<CommissionDto>> Handle(
        CancelCommissionCommand request, CancellationToken ct)
    {
        var commission = await db.Set<Commission>().FindAsync([request.Id], ct);
        if (commission is null)
            return Result<CommissionDto>.Failure(Error.NotFound("Commission", request.Id));

        commission.Cancel();
        await db.SaveChangesAsync(ct);

        return Result<CommissionDto>.Success(CommissionMapper.MapToDto(commission));
    }
}

// ── Mapper ─────────────────────────────────────────────────

internal static class CommissionMapper
{
    public static CommissionDto MapToDto(Commission c)
        => new(c.Id, c.AmbassadorUserId, c.ReferralConversionId,
               c.Amount, c.Currency, c.Status.ToString(),
               c.CreatedAt, c.PaidAt, c.PaymentReference);
}
