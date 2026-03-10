using FAME.Infrastructure.Caching;
using FAME.Infrastructure.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FAME.Infrastructure.Jobs;

/// <summary>
/// Recurring background jobs registered with Hangfire.
/// These run on a schedule to maintain data consistency and housekeeping.
/// </summary>
public static class RecurringJobs
{
    /// <summary>
    /// Register all recurring jobs. Called once at startup.
    /// </summary>
    public static void RegisterAll(IJobService jobService)
    {
        // Expire stale refresh tokens — every 6 hours
        jobService.AddOrUpdateRecurring<TokenCleanupJob>(
            "token-cleanup",
            job => job.ExecuteAsync(),
            "0 */6 * * *");

        // Expire ended enrollments — daily at 1:00 AM
        jobService.AddOrUpdateRecurring<EnrollmentExpiryJob>(
            "enrollment-expiry",
            job => job.ExecuteAsync(),
            "0 1 * * *");

        // Rebuild search indexes — daily at 3:00 AM
        jobService.AddOrUpdateRecurring<SearchIndexRebuildJob>(
            "search-index-rebuild",
            job => job.ExecuteAsync(),
            "0 3 * * *");

        // Clear expired cache entries — every 30 minutes
        jobService.AddOrUpdateRecurring<CacheMaintenanceJob>(
            "cache-maintenance",
            job => job.ExecuteAsync(),
            "*/30 * * * *");
    }
}

/// <summary>
/// Deletes expired refresh tokens from the database.
/// </summary>
public sealed partial class TokenCleanupJob
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TokenCleanupJob> _logger;

    public TokenCleanupJob(IServiceScopeFactory scopeFactory, ILogger<TokenCleanupJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<Persistence.ApplicationDbContext>();

        var cutoff = DateTimeOffset.UtcNow;
        var deleted = await db.Database.ExecuteSqlInterpolatedAsync(
            $"DELETE FROM refresh_tokens WHERE expires_at < {cutoff} OR is_revoked = true");

        LogTokensCleanedUp(deleted);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "[JOB] Token cleanup: removed {Count} expired/revoked tokens")]
    private partial void LogTokensCleanedUp(int count);
}

/// <summary>
/// Marks enrollments as expired when their end date has passed.
/// </summary>
public sealed partial class EnrollmentExpiryJob
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EnrollmentExpiryJob> _logger;

    public EnrollmentExpiryJob(IServiceScopeFactory scopeFactory, ILogger<EnrollmentExpiryJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<Persistence.ApplicationDbContext>();

        var now = DateTimeOffset.UtcNow;
        var expired = await db.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE enrollments SET status = 'Expired' WHERE status = 'Active' AND ends_at IS NOT NULL AND ends_at < {now}");

        LogEnrollmentsExpired(expired);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "[JOB] Enrollment expiry: marked {Count} enrollments as expired")]
    private partial void LogEnrollmentsExpired(int count);
}

/// <summary>
/// Incrementally rebuilds search indexes from database state.
/// </summary>
public sealed partial class SearchIndexRebuildJob
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SearchIndexRebuildJob> _logger;

    public SearchIndexRebuildJob(IServiceScopeFactory scopeFactory, ILogger<SearchIndexRebuildJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var search = scope.ServiceProvider.GetRequiredService<ISearchService>();
        var db = scope.ServiceProvider.GetRequiredService<Persistence.ApplicationDbContext>();

        // Re-index courses
        var courses = await db.Database
            .SqlQueryRaw<CourseSearchDoc>(
                """
                SELECT id AS "Id", title AS "Title", description AS "Description",
                       slug AS "Slug", status AS "Status"
                FROM courses WHERE is_deleted = false
                """)
            .ToListAsync();

        if (courses.Count > 0)
        {
            await search.IndexManyAsync("courses", courses);
        }

        // Re-index questions
        var questions = await db.Database
            .SqlQueryRaw<QuestionSearchDoc>(
                """
                SELECT id AS "Id", text AS "Text", explanation AS "Explanation"
                FROM questions WHERE is_deleted = false
                """)
            .ToListAsync();

        if (questions.Count > 0)
        {
            await search.IndexManyAsync("questions", questions);
        }

        LogSearchIndexRebuilt(courses.Count, questions.Count);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "[JOB] Search index rebuild: {CourseCount} courses, {QuestionCount} questions")]
    private partial void LogSearchIndexRebuilt(int courseCount, int questionCount);

    // Lightweight DTOs for search indexing
    private sealed record CourseSearchDoc
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string Slug { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
    }

    private sealed record QuestionSearchDoc
    {
        public Guid Id { get; init; }
        public string Text { get; init; } = string.Empty;
        public string Explanation { get; init; } = string.Empty;
    }
}

/// <summary>
/// Periodic cache maintenance — remove stale patterns.
/// </summary>
public sealed partial class CacheMaintenanceJob
{
    private readonly ICacheService _cache;
    private readonly ILogger<CacheMaintenanceJob> _logger;

    public CacheMaintenanceJob(ICacheService cache, ILogger<CacheMaintenanceJob> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        // Clean up dashboard stats cache (regenerated on demand)
        await _cache.RemoveByPrefixAsync("dashboard:");

        // Clean up expired session data
        await _cache.RemoveByPrefixAsync("session:expired:");

        LogCacheMaintenanceCompleted();
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "[JOB] Cache maintenance completed")]
    private partial void LogCacheMaintenanceCompleted();
}
