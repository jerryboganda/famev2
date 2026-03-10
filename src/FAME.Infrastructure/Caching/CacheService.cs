using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Text.Json;

namespace FAME.Infrastructure.Caching;

/// <summary>
/// Redis-backed distributed cache service with JSON serialization.
/// Wraps IDistributedCache with typed get/set operations.
/// </summary>
public interface ICacheService
{
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default);
    Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken ct = default);
    Task RemoveAsync(string key, CancellationToken ct = default);
    Task RemoveByPrefixAsync(string prefix, CancellationToken ct = default);
    Task<T> GetOrSetAsync<T>(string key, Func<CancellationToken, Task<T>> factory, TimeSpan? expiry = null, CancellationToken ct = default);
}

public sealed partial class RedisCacheService : ICacheService
{
    private readonly IDistributedCache _cache;
    private readonly IConnectionMultiplexer? _redis;
    private readonly ILogger<RedisCacheService> _logger;
    private readonly string _instanceName;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public RedisCacheService(
        IDistributedCache cache,
        IConnectionMultiplexer redis,
        ILogger<RedisCacheService> logger,
        string instanceName = "fame:")
    {
        _cache = cache;
        _redis = redis;
        _logger = logger;
        _instanceName = instanceName;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        var json = await _cache.GetStringAsync(key, ct);
        return json is null ? default : JsonSerializer.Deserialize<T>(json, JsonOptions);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(value, JsonOptions);
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiry ?? TimeSpan.FromMinutes(5)
        };

        await _cache.SetStringAsync(key, json, options, ct);
    }

    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        await _cache.RemoveAsync(key, ct);
    }

    public async Task RemoveByPrefixAsync(string prefix, CancellationToken ct = default)
    {
        if (_redis is null)
        {
            LogPrefixDeletionSkipped(prefix);
            return;
        }

        var fullPrefix = $"{_instanceName}{prefix}*";
        var server = _redis.GetServers().FirstOrDefault();
        if (server is null)
        {
            return;
        }

        var keysDeleted = 0;
        var db = _redis.GetDatabase();

        await foreach (var key in server.KeysAsync(pattern: fullPrefix))
        {
            await db.KeyDeleteAsync(key);
            keysDeleted++;
        }

        LogPrefixDeletionCompleted(prefix, keysDeleted);
    }

    public async Task<T> GetOrSetAsync<T>(string key, Func<CancellationToken, Task<T>> factory, TimeSpan? expiry = null, CancellationToken ct = default)
    {
        var cached = await GetAsync<T>(key, ct);
        if (cached is not null)
        {
            return cached;
        }

        var value = await factory(ct);
        await SetAsync(key, value, expiry, ct);
        return value;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "[CACHE] RemoveByPrefixAsync skipped — no IConnectionMultiplexer available (prefix: {Prefix})")]
    private partial void LogPrefixDeletionSkipped(string prefix);

    [LoggerMessage(Level = LogLevel.Information, Message = "[CACHE] Removed {Count} keys with prefix '{Prefix}'")]
    private partial void LogPrefixDeletionCompleted(string prefix, int count);
}
