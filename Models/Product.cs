using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthCrudApi.Models;

/// <summary>
/// Represents a product item stored in the catalog.
/// </summary>
public class Product
{
    /// <summary>
    /// Unique identifier of the product.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Product display name.
    /// </summary>
    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Detailed product description.
    /// </summary>
    [MaxLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// Product category name.
    /// </summary>
    [Required]
    [MaxLength(60)]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Unit price in USD.
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    /// <summary>
    /// Available units in stock.
    /// </summary>
    public int StockQuantity { get; set; }

    /// <summary>
    /// UTC timestamp when the product was created.
    /// </summary>
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// UTC timestamp when the product was last updated.
    /// </summary>
    public DateTime? UpdatedAtUtc { get; set; }

    /// <summary>
    /// Identifier of the user who created the product, if created via API.
    /// </summary>
    [MaxLength(450)]
    public string? CreatedByUserId { get; set; }
}
