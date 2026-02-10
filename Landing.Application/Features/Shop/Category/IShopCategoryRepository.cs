namespace Landing.Application.Features.Shop.Category;

/// <summary>
/// Shop category read/write. Implemented in Infrastructure.
/// </summary>
public interface IShopCategoryRepository
{
    Task<Domain.Entities.Shop.Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Domain.Entities.Shop.Category>> GetTreeAsync(bool activeOnly, CancellationToken cancellationToken = default);
    Task<List<Domain.Entities.Shop.Category>> GetFlatAsync(bool activeOnly, CancellationToken cancellationToken = default);
    Task<bool> HasChildrenAsync(Guid id, CancellationToken cancellationToken = default);
}
