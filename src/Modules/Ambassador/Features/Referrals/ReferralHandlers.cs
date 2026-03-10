using FAME.Infrastructure.Persistence;
using FAME.Modules.Ambassador.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FAME.Modules.Ambassador.Features.Referrals;

// ── Queries ────────────────────────────────────────────────

public sealed record ListMyReferralCodesQuery(ClaimsPrincipal User) : IRequest<List<ReferralCodeDto>>;
public sealed record ListAllReferralCodesQuery(Guid? AmbassadorId) : IRequest<List<ReferralCodeDto>>;
public sealed record GetReferralCodeQuery(Guid Id) : IRequest<Result<ReferralCodeDto>>;
public sealed record ValidateReferralCodeQuery(string Code) : IRequest<Result<ReferralCodeDto>>;

// ── Commands ───────────────────────────────────────────────

public sealed record CreateReferralCodeCommand(CreateReferralCodeRequest Request, ClaimsPrincipal User)
    : IRequest<Result<ReferralCodeDto>>;

public sealed record UpdateReferralCodeCommand(Guid Id, UpdateReferralCodeRequest Request)
    : IRequest<Result<ReferralCodeDto>>;

public sealed record ActivateReferralCodeCommand(Guid Id) : IRequest<Result<ReferralCodeDto>>;
public sealed record DisableReferralCodeCommand(Guid Id) : IRequest<Result<ReferralCodeDto>>;
public sealed record RecordClickCommand(string Code) : IRequest<Result<MessageResponse>>;

// ── Handlers ───────────────────────────────────────────────

internal sealed class ListMyReferralCodesHandler(ApplicationDbContext db)
    : IRequestHandler<ListMyReferralCodesQuery, List<ReferralCodeDto>>
{
    public async Task<List<ReferralCodeDto>> Handle(
        ListMyReferralCodesQuery request, CancellationToken ct)
    {
        var userId = Guid.Parse(request.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return await db.Set<ReferralCode>().AsNoTracking()
            .Where(r => r.AmbassadorUserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => ReferralMapper.MapToDto(r))
            .ToListAsync(ct);
    }
}

internal sealed class ListAllReferralCodesHandler(ApplicationDbContext db)
    : IRequestHandler<ListAllReferralCodesQuery, List<ReferralCodeDto>>
{
    public async Task<List<ReferralCodeDto>> Handle(
        ListAllReferralCodesQuery request, CancellationToken ct)
    {
        var query = db.Set<ReferralCode>().AsNoTracking();

        if (request.AmbassadorId.HasValue)
            query = query.Where(r => r.AmbassadorUserId == request.AmbassadorId.Value);

        return await query
            .OrderByDescending(r => r.CreatedAt)
            .Take(200)
            .Select(r => ReferralMapper.MapToDto(r))
            .ToListAsync(ct);
    }
}

internal sealed class GetReferralCodeHandler(ApplicationDbContext db)
    : IRequestHandler<GetReferralCodeQuery, Result<ReferralCodeDto>>
{
    public async Task<Result<ReferralCodeDto>> Handle(GetReferralCodeQuery request, CancellationToken ct)
    {
        var code = await db.Set<ReferralCode>().AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == request.Id, ct);

        return code is null
            ? Result<ReferralCodeDto>.Failure(Error.NotFound("ReferralCode", request.Id))
            : Result<ReferralCodeDto>.Success(ReferralMapper.MapToDto(code));
    }
}

internal sealed class ValidateReferralCodeHandler(ApplicationDbContext db)
    : IRequestHandler<ValidateReferralCodeQuery, Result<ReferralCodeDto>>
{
    public async Task<Result<ReferralCodeDto>> Handle(
        ValidateReferralCodeQuery request, CancellationToken ct)
    {
        var upper = request.Code.ToUpperInvariant();
        var code = await db.Set<ReferralCode>().AsNoTracking()
            .FirstOrDefaultAsync(r => r.Code == upper &&
                r.Status == ReferralCodeStatus.Active, ct);

        if (code is null)
            return Result<ReferralCodeDto>.Failure(Error.NotFound("ReferralCode", request.Code));

        if (code.ExpiresAt.HasValue && code.ExpiresAt.Value < DateTimeOffset.UtcNow)
            return Result<ReferralCodeDto>.Failure(Error.Validation("Referral code has expired."));

        return Result<ReferralCodeDto>.Success(ReferralMapper.MapToDto(code));
    }
}

internal sealed class CreateReferralCodeHandler(ApplicationDbContext db)
    : IRequestHandler<CreateReferralCodeCommand, Result<ReferralCodeDto>>
{
    public async Task<Result<ReferralCodeDto>> Handle(
        CreateReferralCodeCommand request, CancellationToken ct)
    {
        var r = request.Request;
        var upper = r.Code.ToUpperInvariant();
        var userId = Guid.Parse(request.User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var exists = await db.Set<ReferralCode>().AnyAsync(c => c.Code == upper, ct);
        if (exists)
            return Result<ReferralCodeDto>.Failure(
                Error.Conflict($"Referral code '{upper}' already exists."));

        var code = ReferralCode.Create(userId, r.Code, r.CommissionPercentage,
            r.Description, r.DiscountPercentage, r.ExpiresAt);

        db.Set<ReferralCode>().Add(code);
        await db.SaveChangesAsync(ct);

        return Result<ReferralCodeDto>.Success(ReferralMapper.MapToDto(code));
    }
}

internal sealed class UpdateReferralCodeHandler(ApplicationDbContext db)
    : IRequestHandler<UpdateReferralCodeCommand, Result<ReferralCodeDto>>
{
    public async Task<Result<ReferralCodeDto>> Handle(
        UpdateReferralCodeCommand request, CancellationToken ct)
    {
        var code = await db.Set<ReferralCode>().FindAsync([request.Id], ct);
        if (code is null)
            return Result<ReferralCodeDto>.Failure(Error.NotFound("ReferralCode", request.Id));

        var r = request.Request;
        code.Update(r.Description, r.CommissionPercentage, r.DiscountPercentage, r.ExpiresAt);
        await db.SaveChangesAsync(ct);

        return Result<ReferralCodeDto>.Success(ReferralMapper.MapToDto(code));
    }
}

internal sealed class ActivateReferralCodeHandler(ApplicationDbContext db)
    : IRequestHandler<ActivateReferralCodeCommand, Result<ReferralCodeDto>>
{
    public async Task<Result<ReferralCodeDto>> Handle(
        ActivateReferralCodeCommand request, CancellationToken ct)
    {
        var code = await db.Set<ReferralCode>().FindAsync([request.Id], ct);
        if (code is null)
            return Result<ReferralCodeDto>.Failure(Error.NotFound("ReferralCode", request.Id));

        code.Activate();
        await db.SaveChangesAsync(ct);

        return Result<ReferralCodeDto>.Success(ReferralMapper.MapToDto(code));
    }
}

internal sealed class DisableReferralCodeHandler(ApplicationDbContext db)
    : IRequestHandler<DisableReferralCodeCommand, Result<ReferralCodeDto>>
{
    public async Task<Result<ReferralCodeDto>> Handle(
        DisableReferralCodeCommand request, CancellationToken ct)
    {
        var code = await db.Set<ReferralCode>().FindAsync([request.Id], ct);
        if (code is null)
            return Result<ReferralCodeDto>.Failure(Error.NotFound("ReferralCode", request.Id));

        code.Disable();
        await db.SaveChangesAsync(ct);

        return Result<ReferralCodeDto>.Success(ReferralMapper.MapToDto(code));
    }
}

internal sealed class RecordClickHandler(ApplicationDbContext db)
    : IRequestHandler<RecordClickCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(RecordClickCommand request, CancellationToken ct)
    {
        var upper = request.Code.ToUpperInvariant();
        var code = await db.Set<ReferralCode>()
            .FirstOrDefaultAsync(r => r.Code == upper, ct);

        if (code is null)
            return Result<MessageResponse>.Failure(Error.NotFound("ReferralCode", request.Code));

        code.RecordClick();
        await db.SaveChangesAsync(ct);

        return Result<MessageResponse>.Success(new MessageResponse("Click recorded."));
    }
}

// ── Mapper ─────────────────────────────────────────────────

internal static class ReferralMapper
{
    public static ReferralCodeDto MapToDto(ReferralCode r)
        => new(r.Id, r.AmbassadorUserId, r.Code, r.Description,
               r.CommissionPercentage, r.DiscountPercentage,
               r.Status.ToString(), r.ExpiresAt,
               r.TotalClicks, r.TotalConversions, r.CreatedAt);
}
