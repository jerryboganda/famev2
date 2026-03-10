using Meilisearch;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace FAME.Infrastructure.Search;

/// <summary>
/// Abstraction for full-text search. Backed by Meilisearch in production.
/// </summary>
public interface ISearchService
{
    /// <summary>Index or update a document in the specified index.</summary>
    Task IndexAsync<T>(string indexName, T document, CancellationToken ct = default) where T : class;

    /// <summary>Index or update multiple documents in the specified index.</summary>
    Task IndexManyAsync<T>(string indexName, IEnumerable<T> documents, CancellationToken ct = default) where T : class;

    /// <summary>Remove a document by its ID from the specified index.</summary>
    Task RemoveAsync(string indexName, string documentId, CancellationToken ct = default);

    /// <summary>Search an index. Returns matching documents with highlights.</summary>
    Task<FameSearchResult<T>> SearchAsync<T>(string indexName, string query, FameSearchOptions? options = null, CancellationToken ct = default) where T : class;

    /// <summary>Configure searchable/filterable/sortable attributes for an index.</summary>
    Task ConfigureIndexAsync(string indexName, IndexSettings settings, CancellationToken ct = default);
}

/// <summary>
/// Search result wrapping hits and metadata.
/// </summary>
public sealed record FameSearchResult<T>(
    IReadOnlyList<T> Hits,
    int EstimatedTotalHits,
    int Offset,
    int Limit,
    long ProcessingTimeMs) where T : class;

/// <summary>
/// Search query options.
/// </summary>
public sealed record FameSearchOptions
{
    public int Offset { get; init; }
    public int Limit { get; init; } = 20;
    public string? Filter { get; init; }
    public IReadOnlyList<string>? Sort { get; init; }
    public IReadOnlyList<string>? AttributesToHighlight { get; init; }
    public IReadOnlyList<string>? AttributesToRetrieve { get; init; }
}

/// <summary>
/// Index configuration settings.
/// </summary>
public sealed record IndexSettings
{
    public IReadOnlyList<string>? SearchableAttributes { get; init; }
    public IReadOnlyList<string>? FilterableAttributes { get; init; }
    public IReadOnlyList<string>? SortableAttributes { get; init; }
    public IReadOnlyList<string>? DisplayedAttributes { get; init; }
    public string PrimaryKey { get; init; } = "id";
}

/// <summary>
/// Meilisearch-backed full-text search implementation.
/// </summary>
public sealed partial class MeilisearchService : ISearchService
{
    private readonly MeilisearchClient _client;
    private readonly ILogger<MeilisearchService> _logger;

    public MeilisearchService(MeilisearchClient client, ILogger<MeilisearchService> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task IndexAsync<T>(string indexName, T document, CancellationToken ct = default) where T : class
    {
        var index = _client.Index(indexName);
        var task = await index.AddDocumentsAsync([document], cancellationToken: ct);
        LogDocumentIndexed(indexName, task.TaskUid);
    }

    public async Task IndexManyAsync<T>(string indexName, IEnumerable<T> documents, CancellationToken ct = default) where T : class
    {
        var index = _client.Index(indexName);
        var docs = documents.ToList();
        var task = await index.AddDocumentsAsync(docs, cancellationToken: ct);
        LogBatchIndexed(indexName, docs.Count, task.TaskUid);
    }

    public async Task RemoveAsync(string indexName, string documentId, CancellationToken ct = default)
    {
        var index = _client.Index(indexName);
        var task = await index.DeleteOneDocumentAsync(documentId, ct);
        LogDocumentRemoved(indexName, documentId, task.TaskUid);
    }

    public async Task<FameSearchResult<T>> SearchAsync<T>(
        string indexName, string query, FameSearchOptions? options = null, CancellationToken ct = default) where T : class
    {
        var index = _client.Index(indexName);

        var searchParams = new SearchQuery
        {
            Q = query,
            Offset = options?.Offset ?? 0,
            Limit = options?.Limit ?? 20,
            Filter = options?.Filter,
            Sort = options?.Sort is { Count: > 0 } sort
                ? sort.ToList()
                : null,
            AttributesToHighlight = options?.AttributesToHighlight is { Count: > 0 } highlight
                ? highlight.ToList()
                : null,
            AttributesToRetrieve = options?.AttributesToRetrieve is { Count: > 0 } retrieve
                ? retrieve.ToList()
                : null,
        };

        var result = await index.SearchAsync<T>(query, searchParams, ct);

        // Extract data from the ISearchable<T> result using JSON roundtrip
        // since the SDK returns a sealed type with limited interface
        var json = JsonSerializer.Serialize(result);
        var parsed = JsonSerializer.Deserialize<MeiliSearchResultDto>(json);

        var hits = result.Hits.ToList().AsReadOnly();
        var estimatedTotal = parsed?.EstimatedTotalHits ?? hits.Count;
        var offset = parsed?.Offset ?? 0;
        var limit = parsed?.Limit ?? (options?.Limit ?? 20);
        var processingTimeMs = parsed?.ProcessingTimeMs ?? 0;

        LogSearchExecuted(indexName, query, estimatedTotal, processingTimeMs);

        return new FameSearchResult<T>(hits, estimatedTotal, offset, limit, processingTimeMs);
    }

    public async Task ConfigureIndexAsync(string indexName, IndexSettings settings, CancellationToken ct = default)
    {
        var index = _client.Index(indexName);

        // Create the index if it doesn't exist
        await _client.CreateIndexAsync(indexName, settings.PrimaryKey, ct);

        var meilisearchSettings = new Settings
        {
            SearchableAttributes = settings.SearchableAttributes?.ToList(),
            FilterableAttributes = settings.FilterableAttributes?.ToList(),
            SortableAttributes = settings.SortableAttributes?.ToList(),
            DisplayedAttributes = settings.DisplayedAttributes?.ToList(),
        };

        await index.UpdateSettingsAsync(meilisearchSettings, ct);
        LogIndexConfigured(indexName);
    }

    /// <summary>DTO for JSON deserialization of Meilisearch response metadata.</summary>
    private sealed class MeiliSearchResultDto
    {
        public int EstimatedTotalHits { get; set; }
        public int Offset { get; set; }
        public int Limit { get; set; }
        public long ProcessingTimeMs { get; set; }
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "[SEARCH] Indexed document in '{Index}', taskUid={TaskUid}")]
    private partial void LogDocumentIndexed(string index, int taskUid);

    [LoggerMessage(Level = LogLevel.Debug, Message = "[SEARCH] Batch indexed {Count} documents in '{Index}', taskUid={TaskUid}")]
    private partial void LogBatchIndexed(string index, int count, int taskUid);

    [LoggerMessage(Level = LogLevel.Debug, Message = "[SEARCH] Removed document '{DocumentId}' from '{Index}', taskUid={TaskUid}")]
    private partial void LogDocumentRemoved(string index, string documentId, int taskUid);

    [LoggerMessage(Level = LogLevel.Information, Message = "[SEARCH] '{Index}' query='{Query}' hits={Hits} time={TimeMs}ms")]
    private partial void LogSearchExecuted(string index, string query, int hits, long timeMs);

    [LoggerMessage(Level = LogLevel.Information, Message = "[SEARCH] Index '{Index}' configured")]
    private partial void LogIndexConfigured(string index);
}

/// <summary>
/// Development no-op search service that logs operations.
/// </summary>
public sealed partial class DevelopmentSearchService : ISearchService
{
    private readonly ILogger<DevelopmentSearchService> _logger;

    public DevelopmentSearchService(ILogger<DevelopmentSearchService> logger)
    {
        _logger = logger;
    }

    public Task IndexAsync<T>(string indexName, T document, CancellationToken ct = default) where T : class
    {
        LogDevOperation("IndexAsync", indexName);
        return Task.CompletedTask;
    }

    public Task IndexManyAsync<T>(string indexName, IEnumerable<T> documents, CancellationToken ct = default) where T : class
    {
        LogDevOperation("IndexManyAsync", indexName);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string indexName, string documentId, CancellationToken ct = default)
    {
        LogDevOperation("RemoveAsync", indexName);
        return Task.CompletedTask;
    }

    public Task<FameSearchResult<T>> SearchAsync<T>(
        string indexName, string query, FameSearchOptions? options = null, CancellationToken ct = default) where T : class
    {
        LogDevOperation("SearchAsync", indexName);
        return Task.FromResult(new FameSearchResult<T>([], 0, 0, options?.Limit ?? 20, 0));
    }

    public Task ConfigureIndexAsync(string indexName, IndexSettings settings, CancellationToken ct = default)
    {
        LogDevOperation("ConfigureIndexAsync", indexName);
        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "[DEV SEARCH] {Operation} on '{Index}' — no-op in development")]
    private partial void LogDevOperation(string operation, string index);
}
