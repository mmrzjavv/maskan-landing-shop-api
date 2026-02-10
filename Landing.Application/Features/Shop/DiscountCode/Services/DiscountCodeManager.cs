using System.Net;
using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Domain.Entities.Shop;
using Landing.Domain.Interfaces.Repositories;
using static Landing.Application.Features.Shop.DiscountCode.DTOs.DiscountCodeDto;

namespace Landing.Application.Features.Shop.DiscountCode.Services;

public class DiscountCodeManager : IDiscountCode
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public DiscountCodeManager(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<OperationResult<GetDiscountCodeDto>> CreateAsync(CreateDiscountCodeDto dto, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetDiscountCodeDto>("CreateDiscountCode");
        try
        {
            var entity = _mapper.Map<Domain.Entities.Shop.DiscountCode>(dto);
            await _unitOfWork.CreateAsync(entity);
            var get = await _unitOfWork.GetAsync<Domain.Entities.Shop.DiscountCode>(x => x.Id == entity.Id, true);
            return op.Succeed("OK", HttpStatusCode.OK, _mapper.Map<GetDiscountCodeDto>(get));
        }
        catch (Exception ex)
        {
            return op.Failed("Error creating discount code", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<GetDiscountCodeDto>> UpdateAsync(Guid id, UpdateDiscountCodeDto dto, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetDiscountCodeDto>("UpdateDiscountCode");
        try
        {
            var entity = await _unitOfWork.GetAsync<Domain.Entities.Shop.DiscountCode>(x => x.Id == id, false);
            if (entity == null) return op.Failed("Not found", HttpStatusCode.NotFound);
            entity.Code = dto.Code;
            entity.Type = dto.Type;
            entity.Value = dto.Value;
            entity.StartAt = dto.StartAt;
            entity.EndAt = dto.EndAt;
            entity.MinOrderAmount = dto.MinOrderAmount;
            entity.MaxUses = dto.MaxUses;
            entity.OncePerUser = dto.OncePerUser;
            entity.IsActive = dto.IsActive;
            entity.ModifyDate = DateTime.UtcNow;
            await _unitOfWork.UpdateAsync(entity);
            var get = await _unitOfWork.GetAsync<Domain.Entities.Shop.DiscountCode>(x => x.Id == id, true);
            return op.Succeed("OK", HttpStatusCode.OK, _mapper.Map<GetDiscountCodeDto>(get));
        }
        catch (Exception ex)
        {
            return op.Failed("Error updating", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<GetDiscountCodeDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetDiscountCodeDto>("GetDiscountCode");
        try
        {
            var entity = await _unitOfWork.GetAsync<Domain.Entities.Shop.DiscountCode>(x => x.Id == id, true);
            if (entity == null) return op.Failed("Not found", HttpStatusCode.NotFound);
            return op.Succeed("OK", HttpStatusCode.OK, _mapper.Map<GetDiscountCodeDto>(entity));
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<GetDiscountCodeDto>>> GetPagedAsync(int take, int skip, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<List<GetDiscountCodeDto>>("GetDiscountCodes");
        try
        {
            var list = await _unitOfWork.GetPagedListAsync<Domain.Entities.Shop.DiscountCode>(take, skip);
            return op.Succeed("OK", HttpStatusCode.OK, _mapper.Map<List<GetDiscountCodeDto>>(list));
        }
        catch (Exception ex)
        {
            return op.Failed("Error listing", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<object>("DeleteDiscountCode");
        try
        {
            var ok = await _unitOfWork.DeleteAsync<Domain.Entities.Shop.DiscountCode>(id);
            if (!ok) return op.Failed("Not found", HttpStatusCode.NotFound);
            return op.Succeed("OK");
        }
        catch (Exception ex)
        {
            return op.Failed("Error deleting", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
}
