using AuthCrudApi.DTOs.Products;

namespace AuthCrudApi.Services;

/// <summary>
/// Provides CRUD and search operations for catalog products.
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Returns a paginated, optionally filtered list of products.
    /// </summary>
    Task<PagedResponse<ProductResponse>> GetProductsAsync(
        ProductQueryParameters query,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a single product by identifier.
    /// </summary>
    Task<ProductResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new product in the database.
    /// </summary>
    Task<ProductResponse> CreateAsync(
        CreateProductRequest request,
        string? userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing product and returns the updated representation, or null if not found.
    /// </summary>
    Task<ProductResponse?> UpdateAsync(
        int id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a product by identifier. Returns false if the product does not exist.
    /// </summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
