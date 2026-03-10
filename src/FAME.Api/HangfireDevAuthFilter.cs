using Hangfire.Dashboard;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace FAME.Api;

/// <summary>
/// Allows all requests to the Hangfire dashboard in development mode.
/// </summary>
public sealed class HangfireDevAuthFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context) => true;
}

/// <summary>
/// Restricts Hangfire dashboard access to users with the Admin role in production.
/// Requires the request to be authenticated via cookie or bearer token.
/// </summary>
public sealed class HangfireAdminAuthFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        var user = httpContext.User;

        return user.Identity?.IsAuthenticated == true
            && user.IsInRole("Admin");
    }
}
