using FAME.Infrastructure.Persistence;
using FAME.Modules.Enrollment.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Enrollment.Features.Plans;

// ── List Plans ──────────────────────────────────────────────────

public sealed record ListPlansQuery(bool IncludeInactive = false) : IRequest<IReadOnlyList<SubscriptionPlanDto>>;

internal sealed class ListPlansHandler(ApplicationDbContext db)
    : IRequestHandler<ListPlansQuery, IReadOnlyList<SubscriptionPlanDto>>
{
    public async Task<IReadOnlyList<SubscriptionPlanDto>> Handle(
        ListPlansQuery request, CancellationToken cancellationToken)
    {
        var query = db.Set<SubscriptionPlan>().AsNoTracking();

        if (!request.IncludeInactive)
            query = query.Where(p => p.IsActive);

        return await query
            .OrderBy(p => p.SortOrder)
            .ThenBy(p => p.Name)
            .Select(p => new SubscriptionPlanDto(
                p.Id, p.Name, p.Slug, p.Description,
                p.PricePkr, p.PriceUsd, p.DurationDays, p.Interval.ToString(),
                p.ExamTrackId, p.IsAllAccess, p.IsActive, p.IsFeatured,
                p.SortOrder, p.MaxStudents, p.FeaturesJson))
            .ToListAsync(cancellationToken);
    }
}

// ── Get Plan ────────────────────────────────────────────────────

public sealed record GetPlanQuery(Guid Id) : IRequest<Result<SubscriptionPlanDto>>;

internal sealed class GetPlanHandler(ApplicationDbContext db)
    : IRequestHandler<GetPlanQuery, Result<SubscriptionPlanDto>>
{
    public async Task<Result<SubscriptionPlanDto>> Handle(
        GetPlanQuery request, CancellationToken cancellationToken)
    {
        var dto = await db.Set<SubscriptionPlan>()
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(p => new SubscriptionPlanDto(
                p.Id, p.Name, p.Slug, p.Description,
                p.PricePkr, p.PriceUsd, p.DurationDays, p.Interval.ToString(),
                p.ExamTrackId, p.IsAllAccess, p.IsActive, p.IsFeatured,
                p.SortOrder, p.MaxStudents, p.FeaturesJson))
            .FirstOrDefaultAsync(cancellationToken);

        return dto is null
            ? Result<SubscriptionPlanDto>.Failure(Error.NotFound("SubscriptionPlan", request.Id))
            : dto;
    }
}

// ── Create Plan ─────────────────────────────────────────────────

public sealed record CreatePlanCommand(CreatePlanRequest Request) : IRequest<Result<SubscriptionPlanDto>>;

internal sealed class CreatePlanHandler(ApplicationDbContext db)
    : IRequestHandler<CreatePlanCommand, Result<SubscriptionPlanDto>>
{
    public async Task<Result<SubscriptionPlanDto>> Handle(
        CreatePlanCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;

        var slugExists = await db.Set<SubscriptionPlan>()
            .AnyAsync(p => p.Slug == req.Slug, cancellationToken);
        if (slugExists)
            return Result<SubscriptionPlanDto>.Failure(Error.Conflict($"Slug '{req.Slug}' is already in use."));

        if (!Enum.TryParse<BillingInterval>(req.Interval, true, out var interval))
            interval = BillingInterval.OneTime;

        var plan = SubscriptionPlan.Create(
            req.Name, req.Slug, req.PricePkr, req.DurationDays, interval,
            req.Description, req.PriceUsd, req.ExamTrackId,
            req.IsAllAccess, req.MaxStudents, req.FeaturesJson);

        db.Set<SubscriptionPlan>().Add(plan);
        await db.SaveChangesAsync(cancellationToken);

        return new SubscriptionPlanDto(
            plan.Id, plan.Name, plan.Slug, plan.Description,
            plan.PricePkr, plan.PriceUsd, plan.DurationDays, plan.Interval.ToString(),
            plan.ExamTrackId, plan.IsAllAccess, plan.IsActive, plan.IsFeatured,
            plan.SortOrder, plan.MaxStudents, plan.FeaturesJson);
    }
}

// ── Update Plan ─────────────────────────────────────────────────

public sealed record UpdatePlanCommand(Guid Id, UpdatePlanRequest Request) : IRequest<Result<SubscriptionPlanDto>>;

internal sealed class UpdatePlanHandler(ApplicationDbContext db)
    : IRequestHandler<UpdatePlanCommand, Result<SubscriptionPlanDto>>
{
    public async Task<Result<SubscriptionPlanDto>> Handle(
        UpdatePlanCommand command, CancellationToken cancellationToken)
    {
        var plan = await db.Set<SubscriptionPlan>()
            .FirstOrDefaultAsync(p => p.Id == command.Id, cancellationToken);

        if (plan is null)
            return Result<SubscriptionPlanDto>.Failure(Error.NotFound("SubscriptionPlan", command.Id));

        var req = command.Request;

        var slugExists = await db.Set<SubscriptionPlan>()
            .AnyAsync(p => p.Slug == req.Slug && p.Id != command.Id, cancellationToken);
        if (slugExists)
            return Result<SubscriptionPlanDto>.Failure(Error.Conflict($"Slug '{req.Slug}' is already in use."));

        if (!Enum.TryParse<BillingInterval>(req.Interval, true, out var interval))
            interval = BillingInterval.OneTime;

        plan.Update(req.Name, req.Slug, req.PricePkr, req.DurationDays, interval,
            req.Description, req.PriceUsd, req.ExamTrackId,
            req.IsAllAccess, req.MaxStudents, req.FeaturesJson);

        await db.SaveChangesAsync(cancellationToken);

        return new SubscriptionPlanDto(
            plan.Id, plan.Name, plan.Slug, plan.Description,
            plan.PricePkr, plan.PriceUsd, plan.DurationDays, plan.Interval.ToString(),
            plan.ExamTrackId, plan.IsAllAccess, plan.IsActive, plan.IsFeatured,
            plan.SortOrder, plan.MaxStudents, plan.FeaturesJson);
    }
}

// ── Delete Plan ─────────────────────────────────────────────────

public sealed record DeletePlanCommand(Guid Id) : IRequest<Result>;

internal sealed class DeletePlanHandler(ApplicationDbContext db)
    : IRequestHandler<DeletePlanCommand, Result>
{
    public async Task<Result> Handle(
        DeletePlanCommand command, CancellationToken cancellationToken)
    {
        var plan = await db.Set<SubscriptionPlan>()
            .FirstOrDefaultAsync(p => p.Id == command.Id, cancellationToken);

        if (plan is null)
            return Result.Failure(Error.NotFound("SubscriptionPlan", command.Id));

        var hasEnrollments = await db.Set<StudentEnrollment>()
            .AnyAsync(e => e.PlanId == command.Id, cancellationToken);
        if (hasEnrollments)
            return Result.Failure(Error.Conflict("Cannot delete a plan with existing enrollments."));

        plan.SoftDelete();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
