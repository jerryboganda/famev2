using Hangfire.Dashboard;

namespace FAME.Api;

/// <summary>
/// Allows all requests to the Hangfire dashboard in development mode.
/// In production, use a proper authorization filter based on roles.
/// </summary>
public sealed class HangfireDevAuthFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context) => true;
}
