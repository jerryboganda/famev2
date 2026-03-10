using Microsoft.Extensions.DependencyInjection;

namespace FAME.SharedKernel.Extensions;

/// <summary>
/// Dependency injection registration for SharedKernel services.
/// </summary>
public static class SharedKernelExtensions
{
    public static IServiceCollection AddSharedKernel(this IServiceCollection services)
    {
        services.AddSingleton<Domain.IDateTimeProvider, Domain.SystemDateTimeProvider>();

        return services;
    }
}
