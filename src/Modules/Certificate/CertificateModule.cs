using FAME.Modules.Certificate.Endpoints;
using FAME.SharedKernel.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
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
        services.AddSingleton(new ModuleAssemblyMarker(typeof(CertificateModule).Assembly));
        services.AddValidatorsFromAssembly(typeof(CertificateModule).Assembly);
        return services;
    }

    public static IEndpointRouteBuilder MapCertificateEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapTemplateEndpoints();
        app.MapCertificateIssuanceEndpoints();
        return app;
    }
}
