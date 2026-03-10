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
        // Register module-specific services here
        // services.AddScoped<ISomeService, SomeService>();

        return services;
    }
}
