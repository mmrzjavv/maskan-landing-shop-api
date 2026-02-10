using Landing.Application.Common.Models;
using static Landing.Application.Features.Shop.PaymentMethod.DTOs.PaymentMethodDto;

namespace Landing.Application.Features.Shop.PaymentMethod;

public interface IPaymentMethod
{
    Task<OperationResult<GetPaymentMethodDto>> CreateAsync(CreatePaymentMethodDto dto, CancellationToken cancellationToken = default);
    Task<OperationResult<GetPaymentMethodDto>> UpdateAsync(Guid id, UpdatePaymentMethodDto dto, CancellationToken cancellationToken = default);
    Task<OperationResult<GetPaymentMethodDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OperationResult<List<GetPaymentMethodDto>>> GetPagedAsync(int take, int skip, CancellationToken cancellationToken = default);
    Task<OperationResult<List<GetPaymentMethodStorefrontDto>>> GetActiveForStorefrontAsync(CancellationToken cancellationToken = default);
    Task<OperationResult<object>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OperationResult<object>> ToggleActiveAsync(Guid id, CancellationToken cancellationToken = default);
}
