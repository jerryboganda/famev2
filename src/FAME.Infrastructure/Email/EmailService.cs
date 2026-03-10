using Microsoft.Extensions.Logging;

namespace FAME.Infrastructure.Email;

/// <summary>
/// Abstraction for sending transactional emails.
/// Backed by Brevo in production.
/// </summary>
public interface IEmailService
{
    Task SendAsync(EmailMessage message, CancellationToken ct = default);
    Task SendTemplateAsync(string templateId, string toEmail, string toName, Dictionary<string, string> variables, CancellationToken ct = default);
}

public sealed record EmailMessage
{
    public required string ToEmail { get; init; }
    public required string ToName { get; init; }
    public required string Subject { get; init; }
    public required string HtmlBody { get; init; }
    public string? PlainTextBody { get; init; }
    public string? FromEmail { get; init; }
    public string? FromName { get; init; }
    public string? ReplyToEmail { get; init; }
}

/// <summary>
/// Development email service that logs emails instead of sending them.
/// </summary>
public sealed partial class DevelopmentEmailService : IEmailService
{
    private readonly ILogger<DevelopmentEmailService> _logger;

    public DevelopmentEmailService(ILogger<DevelopmentEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        LogEmailSent(message.ToEmail, message.Subject, message.HtmlBody.Length);
        return Task.CompletedTask;
    }

    public Task SendTemplateAsync(string templateId, string toEmail, string toName, Dictionary<string, string> variables, CancellationToken ct = default)
    {
        LogTemplateSent(toEmail, templateId, string.Join(", ", variables.Keys));
        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "[DEV EMAIL] To: {To} | Subject: {Subject} | Body length: {Length}")]
    private partial void LogEmailSent(string to, string subject, int length);

    [LoggerMessage(Level = LogLevel.Information, Message = "[DEV EMAIL TEMPLATE] To: {To} | Template: {Template} | Vars: {Vars}")]
    private partial void LogTemplateSent(string to, string template, string vars);
}
