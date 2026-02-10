using Landing.Application.Features.Shop.Category;
using Landing.Domain.Entities.Shop;
using Landing.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Landing.Infrastructure.Data.Repositories;

public class ShopCategoryRepository : IShopCategoryRepository
{
    private readonly LandingContext _context;

    public ShopCategoryRepository(LandingContext context)
    {
        _context = context;
    }

    public async Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<List<Category>> GetTreeAsync(bool activeOnly, CancellationToken cancellationToken = default)
    {
        IQueryable<Category> query = _context.Categories.AsNoTracking().Include(c => c.Children);
        if (activeOnly) query = query.Where(c => c.IsActive);
        return await query.OrderBy(c => c.SortOrder).ThenBy(c => c.Name).ToListAsync(cancellationToken);
    }

    public async Task<List<Category>> GetFlatAsync(bool activeOnly, CancellationToken cancellationToken = default)
    {
        var query = _context.Categories.AsNoTracking();
        if (activeOnly) query = query.Where(c => c.IsActive);
        return await query.OrderBy(c => c.SortOrder).ThenBy(c => c.Name).ToListAsync(cancellationToken);
    }

    public Task<bool> HasChildrenAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _context.Categories.AnyAsync(c => c.ParentId == id, cancellationToken);
    }
}
