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
        // Register module-specific services here
        // services.AddScoped<ISomeService, SomeService>();

        return services;
    }
}
