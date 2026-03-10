#pragma warning disable CA1862 // EF Core translates ToUpperInvariant() to SQL
using FAME.Infrastructure.Persistence;
using FAME.Modules.Payment.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Payment.Features.Orders;

// ── Create Order ────────────────────────────────────────────

public sealed record CreateOrderCommand(Guid StudentId, CreateOrderRequest Request)
    : IRequest<Result<PaymentOrderDto>>;

internal sealed class CreateOrderHandler(ApplicationDbContext db)
    : IRequestHandler<CreateOrderCommand, Result<PaymentOrderDto>>
{
    public async Task<Result<PaymentOrderDto>> Handle(
        CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;

        if (!Enum.TryParse<PaymentGateway>(req.Gateway, true, out var gateway))
            return Result<PaymentOrderDto>.Failure(Error.Validation($"Invalid gateway: {req.Gateway}"));

        // Fetch plan info from Enrollment module's subscription_plans table
        // Using raw query to avoid cross-module project reference
        var planAmount = await db.Database
            .SqlQueryRaw<decimal?>(
                "SELECT price_pkr AS \"Value\" FROM subscription_plans WHERE id = {0} AND is_active = true AND is_deleted = false",
                req.PlanId)
            .FirstOrDefaultAsync(cancellationToken);

        if (planAmount is null)
            return Result<PaymentOrderDto>.Failure(Error.NotFound("SubscriptionPlan", req.PlanId));

        var amount = planAmount.Value;
        decimal discountAmount = 0;
        Guid? couponId = null;

        // Apply coupon if provided
        if (!string.IsNullOrWhiteSpace(req.CouponCode))
        {
            var coupon = await db.Set<Coupon>()
                .FirstOrDefaultAsync(c => c.Code == req.CouponCode.ToUpperInvariant(), cancellationToken);

            if (coupon is null)
                return Result<PaymentOrderDto>.Failure(Error.Validation($"Coupon '{req.CouponCode}' not found."));

            if (!coupon.IsValid)
                return Result<PaymentOrderDto>.Failure(Error.Validation("This coupon is no longer valid."));

            discountAmount = coupon.CalculateDiscount(amount);
            couponId = coupon.Id;
            coupon.IncrementUsage();
        }

        var order = PaymentOrder.Create(
            command.StudentId, req.PlanId, amount, req.Currency, gateway,
            couponId: couponId, discountAmount: discountAmount);

        db.Set<PaymentOrder>().Add(order);
        await db.SaveChangesAsync(cancellationToken);

        return MapToDto(order);
    }

    internal static PaymentOrderDto MapToDto(PaymentOrder o) => new(
        o.Id, o.StudentId, o.PlanId, o.OrderNumber,
        o.AmountPkr, o.AmountUsd, o.Currency,
        o.Gateway.ToString(), o.Status.ToString(),
        o.GatewayTransactionId, o.CouponId, o.DiscountAmount, o.FinalAmount,
        o.PaidAt, o.FailureReason, o.Notes, o.CreatedAt);
}

// ── Confirm Payment (manual or webhook callback) ────────────

public sealed record ConfirmPaymentCommand(Guid OrderId, ConfirmPaymentRequest Request)
    : IRequest<Result<PaymentOrderDto>>;

internal sealed class ConfirmPaymentHandler(ApplicationDbContext db)
    : IRequestHandler<ConfirmPaymentCommand, Result<PaymentOrderDto>>
{
    public async Task<Result<PaymentOrderDto>> Handle(
        ConfirmPaymentCommand command, CancellationToken cancellationToken)
    {
        var order = await db.Set<PaymentOrder>()
            .FirstOrDefaultAsync(o => o.Id == command.OrderId, cancellationToken);

        if (order is null)
            return Result<PaymentOrderDto>.Failure(Error.NotFound("PaymentOrder", command.OrderId));

        if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Processing)
            return Result<PaymentOrderDto>.Failure(
                Error.Validation($"Cannot confirm order with status '{order.Status}'."));

        order.MarkCompleted(command.Request.GatewayTransactionId, command.Request.GatewayResponse);
        await db.SaveChangesAsync(cancellationToken);

        return CreateOrderHandler.MapToDto(order);
    }
}

// ── Get Order ───────────────────────────────────────────────

public sealed record GetOrderQuery(Guid OrderId) : IRequest<Result<PaymentOrderDto>>;

internal sealed class GetOrderHandler(ApplicationDbContext db)
    : IRequestHandler<GetOrderQuery, Result<PaymentOrderDto>>
{
    public async Task<Result<PaymentOrderDto>> Handle(
        GetOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await db.Set<PaymentOrder>()
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        return order is null
            ? Result<PaymentOrderDto>.Failure(Error.NotFound("PaymentOrder", request.OrderId))
            : CreateOrderHandler.MapToDto(order);
    }
}

// ── List Student Orders ─────────────────────────────────────

public sealed record ListMyOrdersQuery(Guid StudentId) : IRequest<IReadOnlyList<PaymentOrderDto>>;

internal sealed class ListMyOrdersHandler(ApplicationDbContext db)
    : IRequestHandler<ListMyOrdersQuery, IReadOnlyList<PaymentOrderDto>>
{
    public async Task<IReadOnlyList<PaymentOrderDto>> Handle(
        ListMyOrdersQuery request, CancellationToken cancellationToken)
    {
        return await db.Set<PaymentOrder>()
            .AsNoTracking()
            .Where(o => o.StudentId == request.StudentId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new PaymentOrderDto(
                o.Id, o.StudentId, o.PlanId, o.OrderNumber,
                o.AmountPkr, o.AmountUsd, o.Currency,
                o.Gateway.ToString(), o.Status.ToString(),
                o.GatewayTransactionId, o.CouponId, o.DiscountAmount, o.FinalAmount,
                o.PaidAt, o.FailureReason, o.Notes, o.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}

// ── List All Orders (Admin) ─────────────────────────────────

public sealed record ListOrdersQuery(OrderStatus? Status = null, int PageSize = 50, int Skip = 0)
    : IRequest<IReadOnlyList<PaymentOrderDto>>;

internal sealed class ListOrdersHandler(ApplicationDbContext db)
    : IRequestHandler<ListOrdersQuery, IReadOnlyList<PaymentOrderDto>>
{
    public async Task<IReadOnlyList<PaymentOrderDto>> Handle(
        ListOrdersQuery request, CancellationToken cancellationToken)
    {
        var query = db.Set<PaymentOrder>().AsNoTracking();

        if (request.Status.HasValue)
            query = query.Where(o => o.Status == request.Status.Value);

        return await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip(request.Skip)
            .Take(request.PageSize)
            .Select(o => new PaymentOrderDto(
                o.Id, o.StudentId, o.PlanId, o.OrderNumber,
                o.AmountPkr, o.AmountUsd, o.Currency,
                o.Gateway.ToString(), o.Status.ToString(),
                o.GatewayTransactionId, o.CouponId, o.DiscountAmount, o.FinalAmount,
                o.PaidAt, o.FailureReason, o.Notes, o.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
