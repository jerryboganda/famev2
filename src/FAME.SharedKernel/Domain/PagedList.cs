namespace FAME.SharedKernel.Domain;

/// <summary>
/// Keyset-based pagination request. More efficient than offset-based for large datasets.
/// </summary>
public sealed record PagedRequest
{
    /// <summary>Cursor for the next page (the ID of the last item on the previous page).</summary>
    public Guid? After { get; init; }

    /// <summary>Number of items per page. Default 20, max 100.</summary>
    public int PageSize { get; init; } = 20;

    /// <summary>Sort field name.</summary>
    public string? SortBy { get; init; }

    /// <summary>Sort direction. Default ascending.</summary>
    public SortDirection SortDirection { get; init; } = SortDirection.Ascending;
}

public enum SortDirection
{
    Ascending,
    Descending
}

/// <summary>
/// Paged response wrapper with cursor-based navigation metadata.
/// </summary>
public sealed record PagedList<T>
{
    public required IReadOnlyList<T> Items { get; init; }

    public required int TotalCount { get; init; }

    public required bool HasNextPage { get; init; }

    public Guid? NextCursor { get; init; }

    public int PageSize { get; init; }

    public static PagedList<T> Empty(int pageSize = 20) => new()
    {
        Items = [],
        TotalCount = 0,
        HasNextPage = false,
        NextCursor = null,
        PageSize = pageSize
    };

    public static PagedList<T> Create(IReadOnlyList<T> items, int totalCount, int pageSize, Guid? nextCursor = null) => new()
    {
        Items = items,
        TotalCount = totalCount,
        HasNextPage = nextCursor.HasValue,
        NextCursor = nextCursor,
        PageSize = pageSize
    };
}
