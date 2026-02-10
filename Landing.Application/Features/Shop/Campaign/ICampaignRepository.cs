using static Landing.Application.Features.Shop.Campaign.DTOs.CampaignDto;

namespace Landing.Application.Features.Shop.Campaign;

public interface ICampaignRepository
{
    Task<Domain.Entities.Shop.Campaign?> GetByIdWithProductsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(List<Domain.Entities.Shop.Campaign> Items, int Total)> GetPagedWithProductsAsync(int skip, int take, CancellationToken cancellationToken = default);
    Task SetProductsAsync(Guid campaignId, List<Guid> productIds, CancellationToken cancellationToken = default);
    Task RemoveProductAsync(Guid campaignId, Guid productId, CancellationToken cancellationToken = default);
    Task<List<Domain.Entities.Shop.Campaign>> GetActiveWithProductsAsync(CancellationToken cancellationToken = default);
    Task<List<CampaignProductDto>> GetCampaignProductDtosAsync(Guid campaignId, CancellationToken cancellationToken = default);
}
