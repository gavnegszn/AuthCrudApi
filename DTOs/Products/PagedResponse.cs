using System.ComponentModel.DataAnnotations;

namespace AuthCrudApi.DTOs.Products;

/// <summary>
/// Query parameters for searching and paginating products.
/// </summary>
public sealed class ProductQueryParameters
{
    /// <summary>
    /// Optional search term matched against product name, description, or category.
    /// </summary>
    [StringLength(100)]
    public string? Search { get; set; }

    /// <summary>
    /// Optional exact category filter (case-insensitive).
    /// </summary>
    [StringLength(60)]
    public string? Category { get; set; }

    /// <summary>
    /// 1-based page number (default is 1).
    /// </summary>
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Number of items per page (1 to 100, default is 10).
    /// </summary>
    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}

/// <summary>
/// Generic paginated result envelope.
/// </summary>
/// <typeparam name="T">Item type contained in the page.</typeparam>
public sealed class PagedResponse<T>
{
    /// <summary>
    /// Items on the current page.
    /// </summary>
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();

    /// <summary>
    /// Current 1-based page number.
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// Configured page size.
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Total number of matching records across all pages.
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Total number of pages available.
    /// </summary>
    public int TotalPages { get; set; }

    /// <summary>
    /// Indicates whether a previous page exists.
    /// </summary>
    public bool HasPreviousPage => PageNumber > 1;

    /// <summary>
    /// Indicates whether a next page exists.
    /// </summary>
    public bool HasNextPage => PageNumber < TotalPages;
}
