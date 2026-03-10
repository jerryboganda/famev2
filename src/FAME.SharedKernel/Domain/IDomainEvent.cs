using MediatR;

namespace FAME.SharedKernel.Domain;

/// <summary>
/// Marker interface for domain events. Published via MediatR notifications.
/// Domain events enable loose coupling between modules.
/// </summary>
public interface IDomainEvent : INotification
{
    DateTimeOffset OccurredAt { get; }
}

/// <summary>
/// Base implementation for domain events with automatic timestamp.
/// </summary>
public abstract record DomainEvent : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; } = DateTimeOffset.UtcNow;
}

/// <summary>
/// Interface for entities that raise domain events.
/// Events are dispatched after SaveChanges via an EF Core interceptor.
/// </summary>
public interface IHasDomainEvents
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    void ClearDomainEvents();
}
