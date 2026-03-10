#pragma warning disable CA1862 // EF Core translates ToUpperInvariant() to SQL
using FAME.Infrastructure.Persistence;
using FAME.Modules.Payment.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Payment.Features.Coupons;

// ── List Coupons ────────────────────────────────────────────

public sealed record ListCouponsQuery(bool IncludeInactive = false)
    : IRequest<IReadOnlyList<CouponDto>>;

internal sealed class ListCouponsHandler(ApplicationDbContext db)
    : IRequestHandler<ListCouponsQuery, IReadOnlyList<CouponDto>>
{
    public async Task<IReadOnlyList<CouponDto>> Handle(
        ListCouponsQuery request, CancellationToken cancellationToken)
    {
        var query = db.Set<Coupon>().AsNoTracking();

        if (!request.IncludeInactive)
            query = query.Where(c => c.IsActive);

        return await query
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CouponDto(
                c.Id, c.Code, c.Description, c.Type.ToString(), c.Value,
                c.MaxDiscountAmount, c.MaxUsages, c.CurrentUsages,
                c.ValidFrom, c.ValidUntil, c.IsActive, c.IsValid,
                c.ExamTrackId, c.PlanId))
            .ToListAsync(cancellationToken);
    }
}

// ── Get Coupon ──────────────────────────────────────────────

public sealed record GetCouponQuery(Guid Id) : IRequest<Result<CouponDto>>;

internal sealed class GetCouponHandler(ApplicationDbContext db)
    : IRequestHandler<GetCouponQuery, Result<CouponDto>>
{
    public async Task<Result<CouponDto>> Handle(
        GetCouponQuery request, CancellationToken cancellationToken)
    {
        var c = await db.Set<Coupon>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        return c is null
            ? Result<CouponDto>.Failure(Error.NotFound("Coupon", request.Id))
            : new CouponDto(
                c.Id, c.Code, c.Description, c.Type.ToString(), c.Value,
                c.MaxDiscountAmount, c.MaxUsages, c.CurrentUsages,
                c.ValidFrom, c.ValidUntil, c.IsActive, c.IsValid,
                c.ExamTrackId, c.PlanId);
    }
}

// ── Create Coupon ───────────────────────────────────────────

public sealed record CreateCouponCommand(CreateCouponRequest Request) : IRequest<Result<CouponDto>>;

internal sealed class CreateCouponHandler(ApplicationDbContext db)
    : IRequestHandler<CreateCouponCommand, Result<CouponDto>>
{
    public async Task<Result<CouponDto>> Handle(
        CreateCouponCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;

        var codeExists = await db.Set<Coupon>()
            .AnyAsync(c => c.Code == req.Code.ToUpperInvariant(), cancellationToken);
        if (codeExists)
            return Result<CouponDto>.Failure(Error.Conflict($"Coupon code '{req.Code}' already exists."));

        if (!Enum.TryParse<CouponType>(req.Type, true, out var type))
            return Result<CouponDto>.Failure(Error.Validation($"Invalid coupon type: {req.Type}"));

        var coupon = Coupon.Create(
            req.Code, type, req.Value, req.MaxUsages,
            req.Description, req.MaxDiscountAmount,
            req.ValidFrom, req.ValidUntil,
            req.ExamTrackId, req.PlanId);

        db.Set<Coupon>().Add(coupon);
        await db.SaveChangesAsync(cancellationToken);

        return new CouponDto(
            coupon.Id, coupon.Code, coupon.Description, coupon.Type.ToString(), coupon.Value,
            coupon.MaxDiscountAmount, coupon.MaxUsages, coupon.CurrentUsages,
            coupon.ValidFrom, coupon.ValidUntil, coupon.IsActive, coupon.IsValid,
            coupon.ExamTrackId, coupon.PlanId);
    }
}

// ── Update Coupon ───────────────────────────────────────────

public sealed record UpdateCouponCommand(Guid Id, UpdateCouponRequest Request) : IRequest<Result<CouponDto>>;

internal sealed class UpdateCouponHandler(ApplicationDbContext db)
    : IRequestHandler<UpdateCouponCommand, Result<CouponDto>>
{
    public async Task<Result<CouponDto>> Handle(
        UpdateCouponCommand command, CancellationToken cancellationToken)
    {
        var coupon = await db.Set<Coupon>()
            .FirstOrDefaultAsync(c => c.Id == command.Id, cancellationToken);

        if (coupon is null)
            return Result<CouponDto>.Failure(Error.NotFound("Coupon", command.Id));

        var req = command.Request;

        var codeExists = await db.Set<Coupon>()
            .AnyAsync(c => c.Code == req.Code.ToUpperInvariant() && c.Id != command.Id, cancellationToken);
        if (codeExists)
            return Result<CouponDto>.Failure(Error.Conflict($"Coupon code '{req.Code}' already exists."));

        if (!Enum.TryParse<CouponType>(req.Type, true, out var type))
            return Result<CouponDto>.Failure(Error.Validation($"Invalid coupon type: {req.Type}"));

        coupon.Update(req.Code, type, req.Value, req.MaxUsages,
            req.Description, req.MaxDiscountAmount,
            req.ValidFrom, req.ValidUntil,
            req.ExamTrackId, req.PlanId);

        await db.SaveChangesAsync(cancellationToken);

        return new CouponDto(
            coupon.Id, coupon.Code, coupon.Description, coupon.Type.ToString(), coupon.Value,
            coupon.MaxDiscountAmount, coupon.MaxUsages, coupon.CurrentUsages,
            coupon.ValidFrom, coupon.ValidUntil, coupon.IsActive, coupon.IsValid,
            coupon.ExamTrackId, coupon.PlanId);
    }
}

// ── Delete Coupon ───────────────────────────────────────────

public sealed record DeleteCouponCommand(Guid Id) : IRequest<Result>;

internal sealed class DeleteCouponHandler(ApplicationDbContext db)
    : IRequestHandler<DeleteCouponCommand, Result>
{
    public async Task<Result> Handle(
        DeleteCouponCommand command, CancellationToken cancellationToken)
    {
        var coupon = await db.Set<Coupon>()
            .FirstOrDefaultAsync(c => c.Id == command.Id, cancellationToken);

        if (coupon is null)
            return Result.Failure(Error.NotFound("Coupon", command.Id));

        coupon.SoftDelete();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

// ── Validate Coupon (public) ────────────────────────────────

public sealed record ValidateCouponQuery(ValidateCouponRequest Request)
    : IRequest<CouponValidationResult>;

internal sealed class ValidateCouponHandler(ApplicationDbContext db)
    : IRequestHandler<ValidateCouponQuery, CouponValidationResult>
{
    public async Task<CouponValidationResult> Handle(
        ValidateCouponQuery request, CancellationToken cancellationToken)
    {
        var coupon = await db.Set<Coupon>()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Code == request.Request.Code.ToUpperInvariant(), cancellationToken);

        if (coupon is null)
            return new CouponValidationResult(false, null, 0, request.Request.OriginalAmount, "Coupon not found.");

        if (!coupon.IsValid)
            return new CouponValidationResult(false, coupon.Code, 0, request.Request.OriginalAmount, "This coupon is no longer valid.");

        var discount = coupon.CalculateDiscount(request.Request.OriginalAmount);

        return new CouponValidationResult(
            true, coupon.Code, discount,
            request.Request.OriginalAmount - discount,
            $"Coupon applied! You save PKR {discount:N0}.");
    }
}
