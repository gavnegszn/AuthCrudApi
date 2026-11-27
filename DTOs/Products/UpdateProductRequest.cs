using System.ComponentModel.DataAnnotations;

namespace AuthCrudApi.DTOs.Products;

/// <summary>
/// Request payload to update an existing product.
/// </summary>
public sealed class UpdateProductRequest
{
    /// <summary>
    /// Updated product name (2 to 120 characters).
    /// </summary>
    [Required]
    [StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Updated product description (up to 1000 characters).
    /// </summary>
    [StringLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// Updated product category (2 to 60 characters).
    /// </summary>
    [Required]
    [StringLength(60, MinimumLength = 2)]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Updated unit price (must be greater than 0).
    /// </summary>
    [Range(typeof(decimal), "0.01", "1000000.00", ErrorMessage = "Price must be between 0.01 and 1,000,000.00.")]
    public decimal Price { get; set; }

    /// <summary>
    /// Updated stock quantity (0 or greater).
    /// </summary>
    [Range(0, 1000000)]
    public int StockQuantity { get; set; }
}
