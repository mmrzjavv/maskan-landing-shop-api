using Landing.Application.Features.Shop.Campaign;
using Landing.Domain.Entities.Shop;
using Landing.Domain.Enums;
using Landing.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using static Landing.Application.Features.Shop.Campaign.DTOs.CampaignDto;

namespace Landing.Infrastructure.Data.Repositories;

public class CampaignRepository : ICampaignRepository
{
    private readonly LandingContext _context;

    public CampaignRepository(LandingContext context)
    {
        _context = context;
    }

    public async Task<Campaign?> GetByIdWithProductsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Campaigns.AsNoTracking().Include(c => c.CampaignProducts).FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<(List<Campaign> Items, int Total)> GetPagedWithProductsAsync(int skip, int take, CancellationToken cancellationToken = default)
    {
        var query = _context.Campaigns.AsNoTracking().Include(c => c.CampaignProducts);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(c => c.CreateDate).Skip(skip).Take(take).ToListAsync(cancellationToken);
        return (items, total);
    }

    public async Task SetProductsAsync(Guid campaignId, List<Guid> productIds, CancellationToken cancellationToken = default)
    {
        await _context.CampaignProducts.Where(cp => cp.CampaignId == campaignId).ExecuteDeleteAsync(cancellationToken);
        foreach (var pid in productIds.Distinct())
            await _context.CampaignProducts.AddAsync(new CampaignProduct { CampaignId = campaignId, ProductId = pid }, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveProductAsync(Guid campaignId, Guid productId, CancellationToken cancellationToken = default)
    {
        await _context.CampaignProducts.Where(cp => cp.CampaignId == campaignId && cp.ProductId == productId).ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<List<Campaign>> GetActiveWithProductsAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _context.Campaigns.AsNoTracking().Include(c => c.CampaignProducts).Where(c => c.IsActive && c.StartAt <= now && c.EndAt >= now).OrderBy(c => c.StartAt).ToListAsync(cancellationToken);
    }

    public async Task<List<CampaignProductDto>> GetCampaignProductDtosAsync(Guid campaignId, CancellationToken cancellationToken = default)
    {
        var campaign = await _context.Campaigns.AsNoTracking().FirstOrDefaultAsync(c => c.Id == campaignId, cancellationToken);
        if (campaign == null) return [];
        var productIds = await _context.CampaignProducts.Where(cp => cp.CampaignId == campaignId).Select(cp => cp.ProductId).ToListAsync(cancellationToken);
        var products = await _context.Products.AsNoTracking().Where(p => productIds.Contains(p.Id)).ToListAsync(cancellationToken);
        return products.Select(p =>
        {
            decimal? priceAfter = campaign.Type == CampaignType.Percent ? p.Price * (1 - (decimal)campaign.Value / 100) : p.Price - campaign.Value;
            return new CampaignProductDto { ProductId = p.Id, ProductName = p.Name, PriceAfterDiscount = priceAfter, Label = campaign.Name };
        }).ToList();
    }
}
