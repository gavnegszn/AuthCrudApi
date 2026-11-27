using System.ComponentModel.DataAnnotations;

namespace AuthCrudApi.DTOs.Products;

/// <summary>
/// Request payload to create a new product.
/// </summary>
public sealed class CreateProductRequest
{
    /// <summary>
    /// Product name (2 to 120 characters).
    /// </summary>
    [Required]
    [StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Optional product description (up to 1000 characters).
    /// </summary>
    [StringLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// Product category (2 to 60 characters).
    /// </summary>
    [Required]
    [StringLength(60, MinimumLength = 2)]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Unit price (must be greater than 0).
    /// </summary>
    [Range(typeof(decimal), "0.01", "1000000.00", ErrorMessage = "Price must be between 0.01 and 1,000,000.00.")]
    public decimal Price { get; set; }

    /// <summary>
    /// Available units in stock (0 or greater).
    /// </summary>
    [Range(0, 1000000)]
    public int StockQuantity { get; set; }
}
