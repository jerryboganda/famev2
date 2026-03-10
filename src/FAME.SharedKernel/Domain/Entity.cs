namespace FAME.SharedKernel.Domain;

/// <summary>
/// Base entity with Guid v7 primary key (time-sortable, globally unique).
/// All domain entities inherit from this.
/// </summary>
public abstract class Entity : IEquatable<Entity>
{
    public Guid Id { get; protected set; } = Guid.CreateVersion7();

    public override bool Equals(object? obj) =>
        obj is Entity entity && Id.Equals(entity.Id);

    public bool Equals(Entity? other) =>
        other is not null && Id.Equals(other.Id);

    public override int GetHashCode() => Id.GetHashCode();

    public static bool operator ==(Entity? left, Entity? right) =>
        Equals(left, right);

    public static bool operator !=(Entity? left, Entity? right) =>
        !Equals(left, right);
}
