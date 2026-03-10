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
        // Register module-specific services here
        // services.AddScoped<ISomeService, SomeService>();

        return services;
    }
}
