using FAME.Modules.Ambassador.Endpoints;
using FAME.SharedKernel.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FAME.Modules.Ambassador;

/// <summary>
/// Referral program, ambassador onboarding, commissions, payouts.
/// Module registration entry point.
/// </summary>
public static class AmbassadorModule
{
    public static IServiceCollection AddAmbassadorModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton(new ModuleAssemblyMarker(typeof(AmbassadorModule).Assembly));
        services.AddValidatorsFromAssembly(typeof(AmbassadorModule).Assembly);
        return services;
    }

    public static IEndpointRouteBuilder MapAmbassadorModuleEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapAmbassadorEndpoints();
        return app;
    }
}
