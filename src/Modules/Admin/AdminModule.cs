using FAME.Modules.Admin.Endpoints;
using FAME.SharedKernel.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FAME.Modules.Admin;

/// <summary>
/// Admin-specific aggregation endpoints and dashboard features.
/// Module registration entry point.
/// </summary>
public static class AdminModule
{
    public static IServiceCollection AddAdminModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton(new ModuleAssemblyMarker(typeof(AdminModule).Assembly));
        services.AddValidatorsFromAssembly(typeof(AdminModule).Assembly);
        return services;
    }

    public static IEndpointRouteBuilder MapAdminModuleEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapAdminEndpoints();
        return app;
    }
}
