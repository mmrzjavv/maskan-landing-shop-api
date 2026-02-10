using Landing.Application.Features.Shop.Product;
using Landing.Domain.Entities.Shop;
using Landing.Domain.Enums;
using Landing.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Landing.Infrastructure.Data.Repositories;

public class ShopProductRepository : IShopProductRepository
{
    private readonly LandingContext _context;

    public ShopProductRepository(LandingContext context)
    {
        _context = context;
    }

    public async Task<Domain.Entities.Shop.Product?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .Include(p => p.ProductCategories)
            .Include(p => p.FieldValues)
            .ThenInclude(fv => fv.ProductField)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<(List<Product> Items, int Total)> GetPagedProductsAsync(int skip, int take, string? search, Guid? categoryId, bool? isActive, CancellationToken cancellationToken = default)
    {
        var query = _context.Products.AsNoTracking();
        if (isActive.HasValue) query = query.Where(p => p.IsActive == isActive.Value);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(p => p.Name.Contains(search) || (p.Description != null && p.Description.Contains(search)));
        if (categoryId.HasValue) query = query.Where(p => p.ProductCategories.Any(pc => pc.CategoryId == categoryId.Value));
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(p => p.CreateDate).Skip(skip).Take(take).ToListAsync(cancellationToken);
        return (items, total);
    }

    public async Task<List<Product>> GetStorefrontProductsAsync(Guid? categoryId, CancellationToken cancellationToken = default)
    {
        var query = _context.Products.AsNoTracking().Where(p => p.IsActive);
        if (categoryId.HasValue) query = query.Where(p => p.ProductCategories.Any(pc => pc.CategoryId == categoryId.Value));
        return await query.OrderByDescending(p => p.CreateDate).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsBySlugAsync(string slug, Guid? excludeId, CancellationToken cancellationToken = default)
    {
        var query = _context.Products.Where(p => p.Slug == slug);
        if (excludeId.HasValue) query = query.Where(p => p.Id != excludeId.Value);
        return await query.AnyAsync(cancellationToken);
    }

    public async Task<Campaign?> GetActiveCampaignForProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _context.CampaignProducts
            .Where(cp => cp.ProductId == productId)
            .Select(cp => cp.Campaign)
            .FirstOrDefaultAsync(c => c.IsActive && c.StartAt <= now && c.EndAt >= now, cancellationToken);
    }

    public async Task AddCategoriesAsync(Guid productId, IReadOnlyList<Guid> categoryIds, CancellationToken cancellationToken = default)
    {
        foreach (var categoryId in categoryIds)
            await _context.ProductCategories.AddAsync(new ProductCategory { ProductId = productId, CategoryId = categoryId }, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task ClearCategoriesAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return _context.ProductCategories.Where(pc => pc.ProductId == productId).ExecuteDeleteAsync(cancellationToken);
    }

    public async Task SetFieldValuesAsync(Guid productId, IReadOnlyList<(Guid FieldId, string Value)> values, CancellationToken cancellationToken = default)
    {
        foreach (var (fieldId, value) in values)
            await _context.ProductFieldValues.AddAsync(new ProductFieldValue { ProductId = productId, ProductFieldId = fieldId, Value = value }, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task ClearFieldValuesAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return _context.ProductFieldValues.Where(pv => pv.ProductId == productId).ExecuteDeleteAsync(cancellationToken);
    }

    public async Task DeleteJunctionDataForProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        await _context.ProductCategories.Where(pc => pc.ProductId == productId).ExecuteDeleteAsync(cancellationToken);
        await _context.ProductFieldValues.Where(pv => pv.ProductId == productId).ExecuteDeleteAsync(cancellationToken);
    }
}
