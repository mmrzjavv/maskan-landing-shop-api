using System.Net;
using Landing.Application.Common.Models;
using Landing.Domain.Entities.Shop;
using Landing.Domain.Interfaces.Repositories;
using static Landing.Application.Features.Shop.ProductField.DTOs.ProductFieldDto;

namespace Landing.Application.Features.Shop.ProductField.Services;

public class ProductFieldManager : IProductField
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductFieldManager(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult<GetProductFieldDto>> CreateAsync(CreateProductFieldDto dto, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetProductFieldDto>("CreateProductField");
        try
        {
            var entity = new Domain.Entities.Shop.ProductField
            {
                Name = dto.Name,
                Type = dto.Type,
                IsRequired = dto.IsRequired,
                OptionsJson = dto.OptionsJson
            };
            await _unitOfWork.CreateAsync(entity);
            return await GetByIdAsync(entity.Id, cancellationToken);
        }
        catch (Exception ex)
        {
            return op.Failed("Error creating", ex.Message, System.Net.HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<GetProductFieldDto>> UpdateAsync(Guid id, UpdateProductFieldDto dto, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetProductFieldDto>("UpdateProductField");
        try
        {
            var entity = await _unitOfWork.GetAsync<Domain.Entities.Shop.ProductField>(x => x.Id == id, false);
            if (entity == null) return op.Failed("Not found", System.Net.HttpStatusCode.NotFound);
            entity.Name = dto.Name;
            entity.Type = dto.Type;
            entity.IsRequired = dto.IsRequired;
            entity.OptionsJson = dto.OptionsJson;
            entity.ModifyDate = DateTime.UtcNow;
            await _unitOfWork.UpdateAsync(entity);
            return await GetByIdAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            return op.Failed("Error updating", ex.Message, System.Net.HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<GetProductFieldDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetProductFieldDto>("GetProductField");
        try
        {
            var entity = await _unitOfWork.GetAsync<Domain.Entities.Shop.ProductField>(x => x.Id == id, true);
            if (entity == null) return op.Failed("Not found", System.Net.HttpStatusCode.NotFound);
            return op.Succeed("OK", System.Net.HttpStatusCode.OK, new GetProductFieldDto { Id = entity.Id, Name = entity.Name, Type = entity.Type, IsRequired = entity.IsRequired, OptionsJson = entity.OptionsJson, CreateDate = entity.CreateDate });
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading", ex.Message, System.Net.HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<GetProductFieldDto>>> GetPagedAsync(int take, int skip, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<List<GetProductFieldDto>>("GetProductFields");
        try
        {
            var list = await _unitOfWork.GetPagedListAsync<Domain.Entities.Shop.ProductField>(take, skip);
            var dtos = list.Select(p => new GetProductFieldDto { Id = p.Id, Name = p.Name, Type = p.Type, IsRequired = p.IsRequired, OptionsJson = p.OptionsJson, CreateDate = p.CreateDate }).ToList();
            return op.Succeed("OK", System.Net.HttpStatusCode.OK, dtos);
        }
        catch (Exception ex)
        {
            return op.Failed("Error listing", ex.Message, System.Net.HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<object>("DeleteProductField");
        try
        {
            var ok = await _unitOfWork.DeleteAsync<Domain.Entities.Shop.ProductField>(id);
            if (!ok) return op.Failed("Not found", System.Net.HttpStatusCode.NotFound);
            return op.Succeed("OK");
        }
        catch (Exception ex)
        {
            return op.Failed("Error deleting", ex.Message, System.Net.HttpStatusCode.InternalServerError);
        }
    }
}
