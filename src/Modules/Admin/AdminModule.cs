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
        // Register module-specific services here
        // services.AddScoped<ISomeService, SomeService>();

        return services;
    }
}
