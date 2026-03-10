using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Serilog.Core;
using Serilog.Events;

namespace FAME.Infrastructure.Logging;

/// <summary>
/// Serilog enricher that adds the current user's ID and email to log events.
/// Provides traceability linking log entries to authenticated users.
/// </summary>
public sealed class CurrentUserEnricher : ILogEventEnricher
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserEnricher(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated != true)
        {
            return;
        }

        var userId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId is not null)
        {
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("UserId", userId));
        }

        var email = user.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        if (email is not null)
        {
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("UserEmail", email));
        }
    }
}

/// <summary>
/// Extension methods for logging registration.
/// </summary>
public static class LoggingExtensions
{
    /// <summary>
    /// Register the CurrentUserEnricher as a Serilog enricher.
    /// Call in Serilog configuration: <c>.Enrich.With(new CurrentUserEnricher(...))</c>
    /// or use <c>services.AddSingleton&lt;ILogEventEnricher, CurrentUserEnricher&gt;()</c>.
    /// </summary>
    public static IServiceCollection AddFameLogging(this IServiceCollection services)
    {
        services.AddSingleton<ILogEventEnricher, CurrentUserEnricher>();
        return services;
    }
}
