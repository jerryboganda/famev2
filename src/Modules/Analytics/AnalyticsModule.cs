using FAME.Modules.Analytics.Endpoints;
using FAME.SharedKernel.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FAME.Modules.Analytics;

/// <summary>
/// Audit logs, user activity, feature flags, dashboards.
/// Module registration entry point.
/// </summary>
public static class AnalyticsModule
{
    public static IServiceCollection AddAnalyticsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton(new ModuleAssemblyMarker(typeof(AnalyticsModule).Assembly));
        services.AddValidatorsFromAssembly(typeof(AnalyticsModule).Assembly);
        return services;
    }

    public static IEndpointRouteBuilder MapAnalyticsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapAuditLogEndpoints();
        app.MapFeatureFlagEndpoints();
        return app;
    }
}
