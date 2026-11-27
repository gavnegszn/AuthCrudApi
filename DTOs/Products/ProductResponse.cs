namespace AuthCrudApi.DTOs.Products;

/// <summary>
/// Product resource representation returned by API endpoints.
/// </summary>
public sealed class ProductResponse
{
    /// <summary>
    /// Unique product identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Product display name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Product description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Product category.
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Unit price.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Units available in stock.
    /// </summary>
    public int StockQuantity { get; set; }

    /// <summary>
    /// UTC timestamp when the product was created.
    /// </summary>
    public DateTime CreatedAtUtc { get; set; }

    /// <summary>
    /// UTC timestamp when the product was last updated, if ever modified.
    /// </summary>
    public DateTime? UpdatedAtUtc { get; set; }
}
