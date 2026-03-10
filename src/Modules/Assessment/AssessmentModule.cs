using FAME.Modules.Assessment.Endpoints;
using FAME.SharedKernel.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FAME.Modules.Assessment;

/// <summary>
/// Question bank, exams, attempts, results, review, spaced repetition.
/// Module registration entry point.
/// </summary>
public static class AssessmentModule
{
    public static IServiceCollection AddAssessmentModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register this module's assembly for EF Core configuration discovery
        services.AddSingleton(new ModuleAssemblyMarker(typeof(AssessmentModule).Assembly));

        // FluentValidation validators from this assembly
        services.AddValidatorsFromAssembly(typeof(AssessmentModule).Assembly);

        return services;
    }

    /// <summary>
    /// Maps Assessment module Minimal API endpoints.
    /// Called from Program.cs after app.Build().
    /// </summary>
    public static IEndpointRouteBuilder MapAssessmentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapQuestionBankEndpoints();
        app.MapQuestionEndpoints();
        app.MapExamEndpoints();
        app.MapAttemptEndpoints();
        return app;
    }
}
