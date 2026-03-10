using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FAME.Infrastructure.Logging;

/// <summary>
/// Middleware that ensures each HTTP request has a correlation ID.
/// If the client sends X-Correlation-Id, it's reused; otherwise a new one is generated.
/// The correlation ID is added to the response headers and Serilog's LogContext.
/// </summary>
public sealed class CorrelationIdMiddleware
{
    private const string HeaderName = "X-Correlation-Id";
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = GetOrGenerateCorrelationId(context);

        // Make it available to downstream components
        context.Items["CorrelationId"] = correlationId;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        // Push to Serilog LogContext
        using (Serilog.Context.LogContext.PushProperty("CorrelationId", correlationId))
        {
            await _next(context);
        }
    }

    private static string GetOrGenerateCorrelationId(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue(HeaderName, out StringValues existing)
            && !StringValues.IsNullOrEmpty(existing))
        {
            return existing.ToString();
        }

        return Guid.NewGuid().ToString("N");
    }
}
