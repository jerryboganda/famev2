using Hangfire;
using Microsoft.Extensions.Logging;

namespace FAME.Infrastructure.Jobs;

/// <summary>
/// Abstraction for scheduling background and recurring jobs.
/// </summary>
public interface IJobService
{
    /// <summary>Enqueue a fire-and-forget background job.</summary>
    string Enqueue<T>(System.Linq.Expressions.Expression<Func<T, Task>> methodCall);

    /// <summary>Schedule a delayed background job.</summary>
    string Schedule<T>(System.Linq.Expressions.Expression<Func<T, Task>> methodCall, TimeSpan delay);

    /// <summary>Add or update a recurring job.</summary>
    void AddOrUpdateRecurring<T>(string jobId, System.Linq.Expressions.Expression<Func<T, Task>> methodCall, string cronExpression);

    /// <summary>Remove a recurring job.</summary>
    void RemoveRecurring(string jobId);
}

/// <summary>
/// Hangfire-backed background job service.
/// </summary>
public sealed partial class HangfireJobService : IJobService
{
    private readonly ILogger<HangfireJobService> _logger;

    public HangfireJobService(ILogger<HangfireJobService> logger)
    {
        _logger = logger;
    }

    public string Enqueue<T>(System.Linq.Expressions.Expression<Func<T, Task>> methodCall)
    {
        var jobId = BackgroundJob.Enqueue(methodCall);
        LogJobEnqueued(jobId, typeof(T).Name);
        return jobId;
    }

    public string Schedule<T>(System.Linq.Expressions.Expression<Func<T, Task>> methodCall, TimeSpan delay)
    {
        var jobId = BackgroundJob.Schedule(methodCall, delay);
        LogJobScheduled(jobId, typeof(T).Name, delay);
        return jobId;
    }

    public void AddOrUpdateRecurring<T>(
        string jobId, System.Linq.Expressions.Expression<Func<T, Task>> methodCall, string cronExpression)
    {
        RecurringJob.AddOrUpdate(jobId, methodCall, cronExpression);
        LogRecurringJobRegistered(jobId, typeof(T).Name, cronExpression);
    }

    public void RemoveRecurring(string jobId)
    {
        RecurringJob.RemoveIfExists(jobId);
        LogRecurringJobRemoved(jobId);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "[JOB] Enqueued {JobId} ({ServiceType})")]
    private partial void LogJobEnqueued(string jobId, string serviceType);

    [LoggerMessage(Level = LogLevel.Information, Message = "[JOB] Scheduled {JobId} ({ServiceType}) after {Delay}")]
    private partial void LogJobScheduled(string jobId, string serviceType, TimeSpan delay);

    [LoggerMessage(Level = LogLevel.Information, Message = "[JOB] Recurring '{JobId}' registered ({ServiceType}, cron={Cron})")]
    private partial void LogRecurringJobRegistered(string jobId, string serviceType, string cron);

    [LoggerMessage(Level = LogLevel.Information, Message = "[JOB] Recurring '{JobId}' removed")]
    private partial void LogRecurringJobRemoved(string jobId);
}
