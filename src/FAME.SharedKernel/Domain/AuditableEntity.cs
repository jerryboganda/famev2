namespace FAME.SharedKernel.Domain;

/// <summary>
/// Base class for entities that track creation and modification metadata.
/// Audit fields are set automatically by the AuditableEntityInterceptor.
/// </summary>
public abstract class AuditableEntity : Entity
{
    public DateTimeOffset CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTimeOffset? ModifiedAt { get; set; }

    public string? ModifiedBy { get; set; }
}
