using Landing.Application.Common.Models;
using static Landing.Application.Features.Shop.Campaign.DTOs.CampaignDto;

namespace Landing.Application.Features.Shop.Campaign;

public interface ICampaign
{
    Task<OperationResult<GetCampaignDto>> CreateAsync(CreateCampaignDto dto, CancellationToken cancellationToken = default);
    Task<OperationResult<GetCampaignDto>> UpdateAsync(Guid id, UpdateCampaignDto dto, CancellationToken cancellationToken = default);
    Task<OperationResult<GetCampaignDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OperationResult<List<GetCampaignDto>>> GetPagedAsync(int take, int skip, CancellationToken cancellationToken = default);
    Task<OperationResult<object>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OperationResult<object>> SetProductsAsync(Guid campaignId, List<Guid> productIds, CancellationToken cancellationToken = default);
    Task<OperationResult<object>> RemoveProductAsync(Guid campaignId, Guid productId, CancellationToken cancellationToken = default);
    Task<OperationResult<List<GetCampaignDto>>> GetActiveForStorefrontAsync(CancellationToken cancellationToken = default);
    Task<OperationResult<List<CampaignProductDto>>> GetCampaignProductsAsync(Guid campaignId, CancellationToken cancellationToken = default);
}
