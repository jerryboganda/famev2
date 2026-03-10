using FAME.Infrastructure.Persistence;
using FAME.Modules.Analytics.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FAME.Modules.Analytics.Features.FeatureFlags;

// ── Queries ────────────────────────────────────────────────

public sealed record ListFeatureFlagsQuery : IRequest<List<FeatureFlagDto>>;
public sealed record GetFeatureFlagQuery(Guid Id) : IRequest<Result<FeatureFlagDto>>;
public sealed record CheckFeatureFlagQuery(string Key) : IRequest<bool>;

// ── Commands ───────────────────────────────────────────────

public sealed record CreateFeatureFlagCommand(CreateFeatureFlagRequest Request)
    : IRequest<Result<FeatureFlagDto>>;

public sealed record UpdateFeatureFlagCommand(Guid Id, UpdateFeatureFlagRequest Request)
    : IRequest<Result<FeatureFlagDto>>;

public sealed record EnableFeatureFlagCommand(Guid Id) : IRequest<Result<FeatureFlagDto>>;
public sealed record DisableFeatureFlagCommand(Guid Id) : IRequest<Result<FeatureFlagDto>>;
public sealed record DeleteFeatureFlagCommand(Guid Id) : IRequest<Result<MessageResponse>>;

// ── Handlers ───────────────────────────────────────────────

internal sealed class ListFeatureFlagsHandler(ApplicationDbContext db)
    : IRequestHandler<ListFeatureFlagsQuery, List<FeatureFlagDto>>
{
    public async Task<List<FeatureFlagDto>> Handle(
        ListFeatureFlagsQuery request, CancellationToken ct)
    {
        return await db.Set<FeatureFlag>().AsNoTracking()
            .OrderBy(f => f.Key)
            .Select(f => FlagMapper.MapToDto(f))
            .ToListAsync(ct);
    }
}

internal sealed class GetFeatureFlagHandler(ApplicationDbContext db)
    : IRequestHandler<GetFeatureFlagQuery, Result<FeatureFlagDto>>
{
    public async Task<Result<FeatureFlagDto>> Handle(
        GetFeatureFlagQuery request, CancellationToken ct)
    {
        var flag = await db.Set<FeatureFlag>().AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == request.Id, ct);

        return flag is null
            ? Result<FeatureFlagDto>.Failure(Error.NotFound("FeatureFlag", request.Id))
            : Result<FeatureFlagDto>.Success(FlagMapper.MapToDto(flag));
    }
}

internal sealed class CheckFeatureFlagHandler(ApplicationDbContext db)
    : IRequestHandler<CheckFeatureFlagQuery, bool>
{
    public async Task<bool> Handle(CheckFeatureFlagQuery request, CancellationToken ct)
    {
        var key = request.Key.ToLowerInvariant();
        return await db.Set<FeatureFlag>().AsNoTracking()
            .AnyAsync(f => f.Key == key && f.IsEnabled, ct);
    }
}

internal sealed class CreateFeatureFlagHandler(ApplicationDbContext db)
    : IRequestHandler<CreateFeatureFlagCommand, Result<FeatureFlagDto>>
{
    public async Task<Result<FeatureFlagDto>> Handle(
        CreateFeatureFlagCommand request, CancellationToken ct)
    {
        var r = request.Request;
        var key = r.Key.ToLowerInvariant();

        var exists = await db.Set<FeatureFlag>().AnyAsync(f => f.Key == key, ct);
        if (exists)
            return Result<FeatureFlagDto>.Failure(
                Error.Conflict($"Feature flag '{key}' already exists."));

        var flag = FeatureFlag.Create(key, r.Description, r.IsEnabled);
        db.Set<FeatureFlag>().Add(flag);
        await db.SaveChangesAsync(ct);

        return Result<FeatureFlagDto>.Success(FlagMapper.MapToDto(flag));
    }
}

internal sealed class UpdateFeatureFlagHandler(ApplicationDbContext db)
    : IRequestHandler<UpdateFeatureFlagCommand, Result<FeatureFlagDto>>
{
    public async Task<Result<FeatureFlagDto>> Handle(
        UpdateFeatureFlagCommand request, CancellationToken ct)
    {
        var flag = await db.Set<FeatureFlag>().FindAsync([request.Id], ct);
        if (flag is null)
            return Result<FeatureFlagDto>.Failure(Error.NotFound("FeatureFlag", request.Id));

        flag.Update(request.Request.Description);
        await db.SaveChangesAsync(ct);

        return Result<FeatureFlagDto>.Success(FlagMapper.MapToDto(flag));
    }
}

internal sealed class EnableFeatureFlagHandler(ApplicationDbContext db)
    : IRequestHandler<EnableFeatureFlagCommand, Result<FeatureFlagDto>>
{
    public async Task<Result<FeatureFlagDto>> Handle(
        EnableFeatureFlagCommand request, CancellationToken ct)
    {
        var flag = await db.Set<FeatureFlag>().FindAsync([request.Id], ct);
        if (flag is null)
            return Result<FeatureFlagDto>.Failure(Error.NotFound("FeatureFlag", request.Id));

        flag.Enable();
        await db.SaveChangesAsync(ct);

        return Result<FeatureFlagDto>.Success(FlagMapper.MapToDto(flag));
    }
}

internal sealed class DisableFeatureFlagHandler(ApplicationDbContext db)
    : IRequestHandler<DisableFeatureFlagCommand, Result<FeatureFlagDto>>
{
    public async Task<Result<FeatureFlagDto>> Handle(
        DisableFeatureFlagCommand request, CancellationToken ct)
    {
        var flag = await db.Set<FeatureFlag>().FindAsync([request.Id], ct);
        if (flag is null)
            return Result<FeatureFlagDto>.Failure(Error.NotFound("FeatureFlag", request.Id));

        flag.Disable();
        await db.SaveChangesAsync(ct);

        return Result<FeatureFlagDto>.Success(FlagMapper.MapToDto(flag));
    }
}

internal sealed class DeleteFeatureFlagHandler(ApplicationDbContext db)
    : IRequestHandler<DeleteFeatureFlagCommand, Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(
        DeleteFeatureFlagCommand request, CancellationToken ct)
    {
        var flag = await db.Set<FeatureFlag>().FindAsync([request.Id], ct);
        if (flag is null)
            return Result<MessageResponse>.Failure(Error.NotFound("FeatureFlag", request.Id));

        db.Set<FeatureFlag>().Remove(flag);
        await db.SaveChangesAsync(ct);

        return Result<MessageResponse>.Success(new MessageResponse("Feature flag deleted."));
    }
}

// ── Mapper ─────────────────────────────────────────────────

internal static class FlagMapper
{
    public static FeatureFlagDto MapToDto(FeatureFlag f)
        => new(f.Id, f.Key, f.Description, f.IsEnabled, f.CreatedAt, f.ModifiedAt);
}
