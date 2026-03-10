namespace FAME.Modules.Identity.Domain;

/// <summary>
/// Domain events related to user identity lifecycle.
/// </summary>
public static class IdentityEvents
{
    public sealed record UserRegistered(Guid UserId, string Email, string FirstName, string LastName)
        : FAME.SharedKernel.Domain.DomainEvent;

    public sealed record UserLoggedIn(Guid UserId, string Email, string IpAddress)
        : FAME.SharedKernel.Domain.DomainEvent;

    public sealed record UserEmailConfirmed(Guid UserId, string Email)
        : FAME.SharedKernel.Domain.DomainEvent;

    public sealed record UserPasswordChanged(Guid UserId)
        : FAME.SharedKernel.Domain.DomainEvent;

    public sealed record UserLockedOut(Guid UserId, string Email)
        : FAME.SharedKernel.Domain.DomainEvent;

    public sealed record UserDeactivated(Guid UserId, string Reason)
        : FAME.SharedKernel.Domain.DomainEvent;
}
