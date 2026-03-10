using FAME.Modules.Content.Endpoints;
using FAME.SharedKernel.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FAME.Modules.Content;

/// <summary>
/// CMS pages, blog, FAQs, help articles, landing pages.
/// Module registration entry point.
/// </summary>
public static class ContentModule
{
    public static IServiceCollection AddContentModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton(new ModuleAssemblyMarker(typeof(ContentModule).Assembly));
        services.AddValidatorsFromAssembly(typeof(ContentModule).Assembly);
        return services;
    }

    public static IEndpointRouteBuilder MapContentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPageEndpoints();
        app.MapBlogEndpoints();
        app.MapFaqEndpoints();
        return app;
    }
}
