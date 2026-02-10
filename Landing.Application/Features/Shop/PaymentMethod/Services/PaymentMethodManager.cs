using System.Net;
using Landing.Application.Common.Models;
using Landing.Domain.Entities.Shop;
using Landing.Domain.Interfaces.Repositories;
using static Landing.Application.Features.Shop.PaymentMethod.DTOs.PaymentMethodDto;

namespace Landing.Application.Features.Shop.PaymentMethod.Services;

public class PaymentMethodManager : IPaymentMethod
{
    private readonly IUnitOfWork _unitOfWork;

    public PaymentMethodManager(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult<GetPaymentMethodDto>> CreateAsync(CreatePaymentMethodDto dto, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetPaymentMethodDto>("CreatePaymentMethod");
        try
        {
            var entity = new Domain.Entities.Shop.PaymentMethod
            {
                Type = dto.Type,
                Name = dto.Name,
                Description = dto.Description,
                DisplayText = dto.DisplayText,
                AccountHolderName = dto.AccountHolderName,
                CardNumber = dto.CardNumber,
                Iban = dto.Iban,
                GatewayName = dto.GatewayName,
                GatewayMerchantId = dto.GatewayMerchantId,
                IsActive = dto.IsActive
            };
            await _unitOfWork.CreateAsync(entity);
            return await GetByIdAsync(entity.Id, cancellationToken);
        }
        catch (Exception ex)
        {
            return op.Failed("Error creating", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<GetPaymentMethodDto>> UpdateAsync(Guid id, UpdatePaymentMethodDto dto, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetPaymentMethodDto>("UpdatePaymentMethod");
        try
        {
            var entity = await _unitOfWork.GetAsync<Domain.Entities.Shop.PaymentMethod>(p => p.Id == id, false);
            if (entity == null) return op.Failed("Not found", HttpStatusCode.NotFound);
            entity.Type = dto.Type;
            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.DisplayText = dto.DisplayText;
            entity.AccountHolderName = dto.AccountHolderName;
            entity.CardNumber = dto.CardNumber;
            entity.Iban = dto.Iban;
            entity.GatewayName = dto.GatewayName;
            entity.GatewayMerchantId = dto.GatewayMerchantId;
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

    public async Task<OperationResult<GetPaymentMethodDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetPaymentMethodDto>("GetPaymentMethod");
        try
        {
            var entity = await _unitOfWork.GetAsync<Domain.Entities.Shop.PaymentMethod>(p => p.Id == id, true);
            if (entity == null) return op.Failed("Not found", HttpStatusCode.NotFound);
            return op.Succeed("OK", HttpStatusCode.OK, MapFull(entity));
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<GetPaymentMethodDto>>> GetPagedAsync(int take, int skip, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<List<GetPaymentMethodDto>>("GetPaymentMethods");
        try
        {
            var list = await _unitOfWork.GetPagedListAsync<Domain.Entities.Shop.PaymentMethod>(take, skip);
            return op.Succeed("OK", HttpStatusCode.OK, list.Select(MapFull).ToList());
        }
        catch (Exception ex)
        {
            return op.Failed("Error listing", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<GetPaymentMethodStorefrontDto>>> GetActiveForStorefrontAsync(CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<List<GetPaymentMethodStorefrontDto>>("GetPaymentMethodsStorefront");
        try
        {
            var list = await _unitOfWork.GetAllByPeridicateAsync<Domain.Entities.Shop.PaymentMethod>(p => p.IsActive);
            var dtos = list.Select(p => new GetPaymentMethodStorefrontDto
            {
                Id = p.Id,
                Type = p.Type,
                Name = p.Name,
                Description = p.Description,
                SafeDisplayText = p.DisplayText ?? (p.CardNumber != null ? $"Card ending {p.CardNumber[^4..]}" : null)
            }).ToList();
            return op.Succeed("OK", HttpStatusCode.OK, dtos);
        }
        catch (Exception ex)
        {
            return op.Failed("Error listing", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<object>("DeletePaymentMethod");
        try
        {
            var ok = await _unitOfWork.DeleteAsync<Domain.Entities.Shop.PaymentMethod>(id);
            if (!ok) return op.Failed("Not found", HttpStatusCode.NotFound);
            return op.Succeed("OK");
        }
        catch (Exception ex)
        {
            return op.Failed("Error deleting", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> ToggleActiveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<object>("TogglePaymentMethod");
        try
        {
            var entity = await _unitOfWork.GetAsync<Domain.Entities.Shop.PaymentMethod>(p => p.Id == id, false);
            if (entity == null) return op.Failed("Not found", HttpStatusCode.NotFound);
            entity.IsActive = !entity.IsActive;
            entity.ModifyDate = DateTime.UtcNow;
            await _unitOfWork.UpdateAsync(entity);
            return op.Succeed("OK");
        }
        catch (Exception ex)
        {
            return op.Failed("Error toggling", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    private static GetPaymentMethodDto MapFull(Domain.Entities.Shop.PaymentMethod p) => new()
    {
        Id = p.Id,
        Type = p.Type,
        Name = p.Name,
        Description = p.Description,
        IsActive = p.IsActive,
        DisplayText = p.DisplayText,
        AccountHolderName = p.AccountHolderName,
        CardNumber = p.CardNumber,
        Iban = p.Iban,
        GatewayName = p.GatewayName,
        GatewayMerchantId = p.GatewayMerchantId,
        CreateDate = p.CreateDate
    };
}
