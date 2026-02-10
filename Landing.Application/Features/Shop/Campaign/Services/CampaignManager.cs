using System.Net;
using Landing.Application.Common.Models;
using Landing.Domain.Entities.Shop;
using Landing.Domain.Interfaces.Repositories;
using static Landing.Application.Features.Shop.Campaign.DTOs.CampaignDto;

namespace Landing.Application.Features.Shop.Campaign.Services;

public class CampaignManager : ICampaign
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICampaignRepository _campaignRepo;

    public CampaignManager(IUnitOfWork unitOfWork, ICampaignRepository campaignRepo)
    {
        _unitOfWork = unitOfWork;
        _campaignRepo = campaignRepo;
    }

    public async Task<OperationResult<GetCampaignDto>> CreateAsync(CreateCampaignDto dto, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetCampaignDto>("CreateCampaign");
        try
        {
            var entity = new Domain.Entities.Shop.Campaign { Name = dto.Name, Description = dto.Description, StartAt = dto.StartAt, EndAt = dto.EndAt, Type = dto.Type, Value = dto.Value, IsActive = dto.IsActive };
            await _unitOfWork.CreateAsync(entity);
            return await GetByIdAsync(entity.Id, cancellationToken);
        }
        catch (Exception ex)
        {
            return op.Failed("Error creating", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<GetCampaignDto>> UpdateAsync(Guid id, UpdateCampaignDto dto, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetCampaignDto>("UpdateCampaign");
        try
        {
            var entity = await _unitOfWork.GetAsync<Domain.Entities.Shop.Campaign>(c => c.Id == id, false);
            if (entity == null) return op.Failed("Not found", HttpStatusCode.NotFound);
            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.StartAt = dto.StartAt;
            entity.EndAt = dto.EndAt;
            entity.Type = dto.Type;
            entity.Value = dto.Value;
            entity.IsActive = dto.IsActive;
            entity.ModifyDate = DateTime.UtcNow;
            await _unitOfWork.UpdateAsync(entity);
            return await GetByIdAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            return op.Failed("Error updating", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<GetCampaignDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetCampaignDto>("GetCampaign");
        try
        {
            var entity = await _campaignRepo.GetByIdWithProductsAsync(id, cancellationToken);
            if (entity == null) return op.Failed("Not found", HttpStatusCode.NotFound);
            var dto = new GetCampaignDto { Id = entity.Id, Name = entity.Name, Description = entity.Description, StartAt = entity.StartAt, EndAt = entity.EndAt, Type = entity.Type, Value = entity.Value, IsActive = entity.IsActive, ProductIds = entity.CampaignProducts.Select(cp => cp.ProductId).ToList(), CreateDate = entity.CreateDate };
            return op.Succeed("OK", HttpStatusCode.OK, dto);
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<GetCampaignDto>>> GetPagedAsync(int take, int skip, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<List<GetCampaignDto>>("GetCampaigns");
        try
        {
            var (list, total) = await _campaignRepo.GetPagedWithProductsAsync(skip, take, cancellationToken);
            var dtos = list.Select(c => new GetCampaignDto { Id = c.Id, Name = c.Name, Description = c.Description, StartAt = c.StartAt, EndAt = c.EndAt, Type = c.Type, Value = c.Value, IsActive = c.IsActive, ProductIds = c.CampaignProducts.Select(cp => cp.ProductId).ToList(), CreateDate = c.CreateDate }).ToList();
            return op.Succeed("OK", HttpStatusCode.OK, dtos);
        }
        catch (Exception ex)
        {
            return op.Failed("Error listing", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<object>("DeleteCampaign");
        try
        {
            await _campaignRepo.SetProductsAsync(id, [], cancellationToken);
            var ok = await _unitOfWork.DeleteAsync<Domain.Entities.Shop.Campaign>(id);
            if (!ok) return op.Failed("Not found", HttpStatusCode.NotFound);
            return op.Succeed("OK");
        }
        catch (Exception ex)
        {
            return op.Failed("Error deleting", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> SetProductsAsync(Guid campaignId, List<Guid> productIds, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<object>("SetCampaignProducts");
        try
        {
            await _campaignRepo.SetProductsAsync(campaignId, productIds ?? [], cancellationToken);
            return op.Succeed("OK");
        }
        catch (Exception ex)
        {
            return op.Failed("Error setting products", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> RemoveProductAsync(Guid campaignId, Guid productId, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<object>("RemoveCampaignProduct");
        try
        {
            await _campaignRepo.RemoveProductAsync(campaignId, productId, cancellationToken);
            return op.Succeed("OK");
        }
        catch (Exception ex)
        {
            return op.Failed("Error removing product", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<GetCampaignDto>>> GetActiveForStorefrontAsync(CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<List<GetCampaignDto>>("GetActiveCampaigns");
        try
        {
            var list = await _campaignRepo.GetActiveWithProductsAsync(cancellationToken);
            var dtos = list.Select(c => new GetCampaignDto { Id = c.Id, Name = c.Name, Description = c.Description, StartAt = c.StartAt, EndAt = c.EndAt, Type = c.Type, Value = c.Value, IsActive = true, ProductIds = c.CampaignProducts.Select(cp => cp.ProductId).ToList(), CreateDate = c.CreateDate }).ToList();
            return op.Succeed("OK", HttpStatusCode.OK, dtos);
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading campaigns", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<CampaignProductDto>>> GetCampaignProductsAsync(Guid campaignId, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<List<CampaignProductDto>>("GetCampaignProducts");
        try
        {
            var dtos = await _campaignRepo.GetCampaignProductDtosAsync(campaignId, cancellationToken);
            return op.Succeed("OK", HttpStatusCode.OK, dtos);
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading products", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
}
