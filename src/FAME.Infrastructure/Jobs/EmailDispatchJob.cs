using FAME.Infrastructure.Email;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FAME.Infrastructure.Jobs;

/// <summary>
/// Background job for sending emails asynchronously via Hangfire.
/// Modules enqueue this job through <see cref="IJobService"/> to avoid blocking request threads.
/// </summary>
public sealed partial class EmailDispatchJob
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EmailDispatchJob> _logger;

    public EmailDispatchJob(IServiceScopeFactory scopeFactory, ILogger<EmailDispatchJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    /// <summary>Send a single email message as a background job.</summary>
    public async Task SendAsync(string toEmail, string toName, string subject, string htmlBody)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

        var message = new EmailMessage
        {
            ToEmail = toEmail,
            ToName = toName,
            Subject = subject,
            HtmlBody = htmlBody,
        };

        try
        {
            await emailService.SendAsync(message);
            LogEmailSent(toEmail, subject);
        }
        catch (Exception ex)
        {
            LogEmailFailed(toEmail, subject, ex.Message);
            throw; // Re-throw so Hangfire retries
        }
    }

    /// <summary>Send a template-based email as a background job.</summary>
    public async Task SendTemplateAsync(
        string templateId, string toEmail, string toName, Dictionary<string, string> variables)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

        try
        {
            await emailService.SendTemplateAsync(templateId, toEmail, toName, variables);
            LogTemplateSent(toEmail, templateId);
        }
        catch (Exception ex)
        {
            LogTemplateFailed(toEmail, templateId, ex.Message);
            throw;
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "[JOB] Email sent to {Email}: {Subject}")]
    private partial void LogEmailSent(string email, string subject);

    [LoggerMessage(Level = LogLevel.Error, Message = "[JOB] Email to {Email} failed ({Subject}): {Error}")]
    private partial void LogEmailFailed(string email, string subject, string error);

    [LoggerMessage(Level = LogLevel.Information, Message = "[JOB] Template email sent to {Email}: template={TemplateId}")]
    private partial void LogTemplateSent(string email, string templateId);

    [LoggerMessage(Level = LogLevel.Error, Message = "[JOB] Template email to {Email} failed (template={TemplateId}): {Error}")]
    private partial void LogTemplateFailed(string email, string templateId, string error);
}
