using FAME.Modules.Enrollment.Endpoints;
using FAME.SharedKernel.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FAME.Modules.Enrollment;

/// <summary>
/// Enrollments, access grants, subscriptions, progress tracking.
/// Module registration entry point.
/// </summary>
public static class EnrollmentModule
{
    public static IServiceCollection AddEnrollmentModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register this module's assembly for EF Core configuration discovery
        services.AddSingleton(new ModuleAssemblyMarker(typeof(EnrollmentModule).Assembly));

        // FluentValidation validators from this assembly
        services.AddValidatorsFromAssembly(typeof(EnrollmentModule).Assembly);

        return services;
    }

    /// <summary>
    /// Maps Enrollment module Minimal API endpoints.
    /// Called from Program.cs after app.Build().
    /// </summary>
    public static IEndpointRouteBuilder MapEnrollmentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPlanEndpoints();
        app.MapStudentEnrollmentEndpoints();
        app.MapProgressEndpoints();
        return app;
    }
}
