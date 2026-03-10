namespace FAME.Modules.Analytics.Features;

// ── Audit Log DTOs ─────────────────────────────────────────

public sealed record AuditLogDto(
    Guid Id, Guid? UserId, string? UserName,
    string EntityType, string? EntityId,
    string Action, string Description,
    string? OldValues, string? NewValues,
    string? IpAddress, DateTimeOffset Timestamp);

public sealed record CreateAuditLogRequest(
    string EntityType, string? EntityId,
    string Action, string Description,
    string? OldValues, string? NewValues);

// ── Feature Flag DTOs ──────────────────────────────────────

public sealed record FeatureFlagDto(
    Guid Id, string Key, string? Description,
    bool IsEnabled, DateTimeOffset CreatedAt, DateTimeOffset? ModifiedAt);

public sealed record CreateFeatureFlagRequest(string Key, string? Description, bool IsEnabled);
public sealed record UpdateFeatureFlagRequest(string? Description);

public sealed record MessageResponse(string Message);
