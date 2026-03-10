using FAME.Infrastructure.Persistence;
using FAME.Modules.Analytics.Domain;
using FAME.SharedKernel.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FAME.Modules.Analytics.Features.AuditLogs;

// ── Queries ────────────────────────────────────────────────

public sealed record ListAuditLogsQuery(
    Guid? UserId, string? EntityType, string? Action,
    DateTimeOffset? From, DateTimeOffset? To, int Take = 100)
    : IRequest<List<AuditLogDto>>;

public sealed record GetAuditLogQuery(Guid Id) : IRequest<Result<AuditLogDto>>;

// ── Commands ───────────────────────────────────────────────

public sealed record CreateAuditLogCommand(CreateAuditLogRequest Request, ClaimsPrincipal User,
    string? IpAddress, string? UserAgent)
    : IRequest<Result<AuditLogDto>>;

// ── Handlers ───────────────────────────────────────────────

internal sealed class ListAuditLogsHandler(ApplicationDbContext db)
    : IRequestHandler<ListAuditLogsQuery, List<AuditLogDto>>
{
    public async Task<List<AuditLogDto>> Handle(ListAuditLogsQuery request, CancellationToken ct)
    {
        var query = db.Set<AuditLog>().AsNoTracking();

        if (request.UserId.HasValue)
            query = query.Where(a => a.UserId == request.UserId.Value);

        if (!string.IsNullOrEmpty(request.EntityType))
            query = query.Where(a => a.EntityType == request.EntityType);

        if (!string.IsNullOrEmpty(request.Action) &&
            Enum.TryParse<AuditAction>(request.Action, true, out var action))
            query = query.Where(a => a.Action == action);

        if (request.From.HasValue)
            query = query.Where(a => a.Timestamp >= request.From.Value);

        if (request.To.HasValue)
            query = query.Where(a => a.Timestamp <= request.To.Value);

        return await query
            .OrderByDescending(a => a.Timestamp)
            .Take(request.Take)
            .Select(a => AuditLogMapper.MapToDto(a))
            .ToListAsync(ct);
    }
}

internal sealed class GetAuditLogHandler(ApplicationDbContext db)
    : IRequestHandler<GetAuditLogQuery, Result<AuditLogDto>>
{
    public async Task<Result<AuditLogDto>> Handle(GetAuditLogQuery request, CancellationToken ct)
    {
        var log = await db.Set<AuditLog>().AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == request.Id, ct);

        return log is null
            ? Result<AuditLogDto>.Failure(Error.NotFound("AuditLog", request.Id))
            : Result<AuditLogDto>.Success(AuditLogMapper.MapToDto(log));
    }
}

internal sealed class CreateAuditLogHandler(ApplicationDbContext db)
    : IRequestHandler<CreateAuditLogCommand, Result<AuditLogDto>>
{
    public async Task<Result<AuditLogDto>> Handle(CreateAuditLogCommand request, CancellationToken ct)
    {
        var r = request.Request;
        Guid? userId = null;
        string? userName = null;

        var sub = request.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (sub is not null && Guid.TryParse(sub, out var uid))
        {
            userId = uid;
            userName = request.User.FindFirstValue(ClaimTypes.Name);
        }

        if (!Enum.TryParse<AuditAction>(r.Action, true, out var action))
            return Result<AuditLogDto>.Failure(Error.Validation($"Invalid action '{r.Action}'."));

        var log = AuditLog.Create(
            userId, userName,
            r.EntityType, r.EntityId,
            action, r.Description,
            r.OldValues, r.NewValues,
            request.IpAddress, request.UserAgent);

        db.Set<AuditLog>().Add(log);
        await db.SaveChangesAsync(ct);

        return Result<AuditLogDto>.Success(AuditLogMapper.MapToDto(log));
    }
}

// ── Mapper ─────────────────────────────────────────────────

internal static class AuditLogMapper
{
    public static AuditLogDto MapToDto(AuditLog a)
        => new(a.Id, a.UserId, a.UserName, a.EntityType, a.EntityId,
               a.Action.ToString(), a.Description,
               a.OldValues, a.NewValues, a.IpAddress, a.Timestamp);
}
