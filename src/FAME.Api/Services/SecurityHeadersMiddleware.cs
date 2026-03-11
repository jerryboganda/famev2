namespace FAME.Api.Services;

/// <summary>
/// Adds security headers to every response.
/// Defense-in-depth: even if Nginx adds headers, the API also adds them.
/// </summary>
public sealed class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            var headers = context.Response.Headers;

            // Prevent clickjacking
            headers.XFrameOptions = "DENY";

            // Prevent MIME-type sniffing
            headers.XContentTypeOptions = "nosniff";

            // Strict transport security (2 years)
            headers["Strict-Transport-Security"] = "max-age=63072000; includeSubDomains; preload";

            // Referrer policy
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

            // Restrict browser feature access
            headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=()";

            // Remove server identification headers
            headers.Remove("Server");
            headers.Remove("X-Powered-By");

            return Task.CompletedTask;
        });

        await _next(context);
    }
}
