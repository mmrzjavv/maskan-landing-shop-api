using Landing.Application.Common.Models;
using static Landing.Application.Features.Shop.DiscountCode.DTOs.DiscountCodeDto;

namespace Landing.Application.Features.Shop.DiscountCode;

public interface IDiscountCode
{
    Task<OperationResult<GetDiscountCodeDto>> CreateAsync(CreateDiscountCodeDto dto, CancellationToken cancellationToken = default);
    Task<OperationResult<GetDiscountCodeDto>> UpdateAsync(Guid id, UpdateDiscountCodeDto dto, CancellationToken cancellationToken = default);
    Task<OperationResult<GetDiscountCodeDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OperationResult<List<GetDiscountCodeDto>>> GetPagedAsync(int take, int skip, CancellationToken cancellationToken = default);
    Task<OperationResult<object>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
