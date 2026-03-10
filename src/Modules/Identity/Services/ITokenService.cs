using System.Security.Claims;
using FAME.Infrastructure.Persistence;

namespace FAME.Modules.Identity.Services;

/// <summary>
/// Generates and validates JWT access tokens and refresh tokens.
/// </summary>
public interface ITokenService
{
    /// <summary>Generate a signed JWT access token for the given user and roles.</summary>
    string GenerateAccessToken(ApplicationUser user, IList<string> roles);

    /// <summary>Generate a cryptographically random refresh token string.</summary>
    string GenerateRefreshTokenString();

    /// <summary>Extract claims principal from an expired access token (for refresh flow).</summary>
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
