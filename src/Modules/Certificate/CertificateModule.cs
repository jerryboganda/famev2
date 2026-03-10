using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FAME.Modules.Certificate;

/// <summary>
/// Certificate templates, issuance, verification.
/// Module registration entry point.
/// </summary>
public static class CertificateModule
{
    public static IServiceCollection AddCertificateModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register module-specific services here
        // services.AddScoped<ISomeService, SomeService>();

        return services;
    }
}
