using FAME.Modules.Catalog.Endpoints;
using FAME.SharedKernel.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FAME.Modules.Catalog;

/// <summary>
/// Exam tracks, courses, sections, lectures, resources, tags.
/// Module registration entry point.
/// </summary>
public static class CatalogModule
{
    public static IServiceCollection AddCatalogModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register this module's assembly for EF Core configuration discovery
        services.AddSingleton(new ModuleAssemblyMarker(typeof(CatalogModule).Assembly));

        // FluentValidation validators from this assembly
        services.AddValidatorsFromAssembly(typeof(CatalogModule).Assembly);

        // Authorization policies for catalog management
        services.AddAuthorizationBuilder()
            .AddPolicy("AdminPolicy", policy =>
                policy.RequireRole(FameRoles.SuperAdmin, FameRoles.Admin))
            .AddPolicy("ContentManagerPolicy", policy =>
                policy.RequireRole(
                    FameRoles.SuperAdmin,
                    FameRoles.Admin,
                    FameRoles.AcademicManager,
                    FameRoles.ContentEditor,
                    FameRoles.Instructor));

        return services;
    }

    /// <summary>
    /// Maps Catalog module Minimal API endpoints.
    /// Called from Program.cs after app.Build().
    /// </summary>
    public static IEndpointRouteBuilder MapCatalogEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapExamTrackEndpoints();
        app.MapCourseEndpoints();
        app.MapCourseSectionEndpoints();
        app.MapMediaEndpoints();
        app.MapSearchEndpoints();
        return app;
    }
}
