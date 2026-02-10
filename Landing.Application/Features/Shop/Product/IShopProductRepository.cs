namespace Landing.Application.Features.Shop.Product;

using Landing.Domain.Entities.Shop;

/// <summary>
/// Handles product junction data and product detail queries. Implemented in Infrastructure.
/// </summary>
public interface IShopProductRepository
{
    Task<Product?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddCategoriesAsync(Guid productId, IReadOnlyList<Guid> categoryIds, CancellationToken cancellationToken = default);
    Task ClearCategoriesAsync(Guid productId, CancellationToken cancellationToken = default);
    Task SetFieldValuesAsync(Guid productId, IReadOnlyList<(Guid FieldId, string Value)> values, CancellationToken cancellationToken = default);
    Task ClearFieldValuesAsync(Guid productId, CancellationToken cancellationToken = default);
    Task DeleteJunctionDataForProductAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<(List<Product> Items, int Total)> GetPagedProductsAsync(int skip, int take, string? search, Guid? categoryId, bool? isActive, CancellationToken cancellationToken = default);
    Task<List<Product>> GetStorefrontProductsAsync(Guid? categoryId, CancellationToken cancellationToken = default);
    Task<bool> ExistsBySlugAsync(string slug, Guid? excludeId, CancellationToken cancellationToken = default);
    Task<Campaign?> GetActiveCampaignForProductAsync(Guid productId, CancellationToken cancellationToken = default);
}
