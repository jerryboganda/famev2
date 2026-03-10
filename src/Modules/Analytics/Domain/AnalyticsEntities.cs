using FAME.SharedKernel.Domain;

namespace FAME.Modules.Analytics.Domain;

public enum AuditAction
{
    Create,
    Update,
    Delete,
    Login,
    Logout,
    Export,
    Import,
    StatusChange,
    Other
}

/// <summary>
/// Immutable audit log entry for tracking user actions across the platform.
/// </summary>
public sealed class AuditLog : Entity
{
    public Guid? UserId { get; private set; }
    public string? UserName { get; private set; }
    public string EntityType { get; private set; } = string.Empty;
    public string? EntityId { get; private set; }
    public AuditAction Action { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public string? OldValues { get; private set; }
    public string? NewValues { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public DateTimeOffset Timestamp { get; private set; }

    private AuditLog() { }

    public static AuditLog Create(
        Guid? userId, string? userName,
        string entityType, string? entityId,
        AuditAction action, string description,
        string? oldValues = null, string? newValues = null,
        string? ipAddress = null, string? userAgent = null)
    {
        return new AuditLog
        {
            UserId = userId,
            UserName = userName,
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            Description = description,
            OldValues = oldValues,
            NewValues = newValues,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            Timestamp = DateTimeOffset.UtcNow
        };
    }
}

/// <summary>
/// Persistent feature flag for progressive rollout.
/// </summary>
public sealed class FeatureFlag : Entity
{
    public string Key { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsEnabled { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? ModifiedAt { get; private set; }

    private FeatureFlag() { }

    public static FeatureFlag Create(string key, string? description, bool isEnabled = false)
    {
        return new FeatureFlag
        {
            Key = key.ToLowerInvariant(),
            Description = description,
            IsEnabled = isEnabled,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void Enable()
    {
        IsEnabled = true;
        ModifiedAt = DateTimeOffset.UtcNow;
    }

    public void Disable()
    {
        IsEnabled = false;
        ModifiedAt = DateTimeOffset.UtcNow;
    }

    public void Update(string? description)
    {
        Description = description;
        ModifiedAt = DateTimeOffset.UtcNow;
    }
}
