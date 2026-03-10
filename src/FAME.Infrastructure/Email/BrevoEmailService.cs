using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FAME.Infrastructure.Email;

/// <summary>
/// Configuration for Brevo (formerly Sendinblue) transactional email API.
/// </summary>
public sealed class BrevoEmailOptions
{
    public const string SectionName = "Email:Brevo";

    /// <summary>Brevo API key.</summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>Default sender email address.</summary>
    public string DefaultFromEmail { get; set; } = "noreply@firstaidmadeeasy.com";

    /// <summary>Default sender display name.</summary>
    public string DefaultFromName { get; set; } = "First Aid Made Easy";

    /// <summary>Brevo API base URL.</summary>
    public string BaseUrl { get; set; } = "https://api.brevo.com/v3";
}

/// <summary>
/// Production email service using Brevo transactional email API.
/// </summary>
public sealed partial class BrevoEmailService : IEmailService, IDisposable
{
    private readonly HttpClient _http;
    private readonly BrevoEmailOptions _options;
    private readonly ILogger<BrevoEmailService> _logger;
    private bool _disposed;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public BrevoEmailService(IOptions<BrevoEmailOptions> options, ILogger<BrevoEmailService> logger)
    {
        _options = options.Value;
        _logger = logger;

        _http = new HttpClient
        {
            BaseAddress = new Uri(_options.BaseUrl),
        };
        _http.DefaultRequestHeaders.Add("api-key", _options.ApiKey);
        _http.DefaultRequestHeaders.Add("accept", "application/json");
    }

    public async Task SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        var payload = new BrevoTransactionalEmail
        {
            Sender = new BrevoEmailAddress
            {
                Email = message.FromEmail ?? _options.DefaultFromEmail,
                Name = message.FromName ?? _options.DefaultFromName,
            },
            To = [new BrevoEmailAddress { Email = message.ToEmail, Name = message.ToName }],
            Subject = message.Subject,
            HtmlContent = message.HtmlBody,
            TextContent = message.PlainTextBody,
            ReplyTo = message.ReplyToEmail is not null
                ? new BrevoEmailAddress { Email = message.ReplyToEmail }
                : null,
        };

        using var response = await _http.PostAsJsonAsync("/smtp/email", payload, JsonOptions, ct);

        if (response.IsSuccessStatusCode)
        {
            LogEmailSent(message.ToEmail, message.Subject);
        }
        else
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            LogEmailFailed(message.ToEmail, message.Subject, (int)response.StatusCode, body);
            response.EnsureSuccessStatusCode(); // Throw to surface the error
        }
    }

    public async Task SendTemplateAsync(
        string templateId, string toEmail, string toName,
        Dictionary<string, string> variables, CancellationToken ct = default)
    {
        if (!long.TryParse(templateId, out var templateIdLong))
        {
            throw new ArgumentException($"Brevo template ID must be numeric, got '{templateId}'.", nameof(templateId));
        }

        var payload = new BrevoTemplateEmail
        {
            TemplateId = templateIdLong,
            To = [new BrevoEmailAddress { Email = toEmail, Name = toName }],
            Params = variables.ToDictionary(kv => kv.Key, kv => (object)kv.Value),
        };

        using var response = await _http.PostAsJsonAsync("/smtp/email", payload, JsonOptions, ct);

        if (response.IsSuccessStatusCode)
        {
            LogTemplateSent(toEmail, templateId);
        }
        else
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            LogTemplateFailed(toEmail, templateId, (int)response.StatusCode, body);
            response.EnsureSuccessStatusCode();
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _http.Dispose();
            _disposed = true;
        }
    }

    // --- Brevo API payload models ---

    private sealed class BrevoTransactionalEmail
    {
        public BrevoEmailAddress? Sender { get; set; }
        public List<BrevoEmailAddress>? To { get; set; }
        public string? Subject { get; set; }
        public string? HtmlContent { get; set; }
        public string? TextContent { get; set; }
        public BrevoEmailAddress? ReplyTo { get; set; }
    }

    private sealed class BrevoTemplateEmail
    {
        public long TemplateId { get; set; }
        public List<BrevoEmailAddress>? To { get; set; }
        public Dictionary<string, object>? Params { get; set; }
    }

    private sealed class BrevoEmailAddress
    {
        public string? Email { get; set; }
        public string? Name { get; set; }
    }

    // --- Logging ---

    [LoggerMessage(Level = LogLevel.Information, Message = "[BREVO] Email sent to {To} — subject: '{Subject}'")]
    private partial void LogEmailSent(string to, string subject);

    [LoggerMessage(Level = LogLevel.Error, Message = "[BREVO] Failed to send email to {To} — subject: '{Subject}', status={StatusCode}, body={Body}")]
    private partial void LogEmailFailed(string to, string subject, int statusCode, string body);

    [LoggerMessage(Level = LogLevel.Information, Message = "[BREVO] Template '{TemplateId}' sent to {To}")]
    private partial void LogTemplateSent(string to, string templateId);

    [LoggerMessage(Level = LogLevel.Error, Message = "[BREVO] Template '{TemplateId}' failed for {To} — status={StatusCode}, body={Body}")]
    private partial void LogTemplateFailed(string to, string templateId, int statusCode, string body);
}
