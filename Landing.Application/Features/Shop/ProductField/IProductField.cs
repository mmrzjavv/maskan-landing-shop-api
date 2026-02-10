using Landing.Application.Common.Models;
using static Landing.Application.Features.Shop.ProductField.DTOs.ProductFieldDto;

namespace Landing.Application.Features.Shop.ProductField;

public interface IProductField
{
    Task<OperationResult<GetProductFieldDto>> CreateAsync(CreateProductFieldDto dto, CancellationToken cancellationToken = default);
    Task<OperationResult<GetProductFieldDto>> UpdateAsync(Guid id, UpdateProductFieldDto dto, CancellationToken cancellationToken = default);
    Task<OperationResult<GetProductFieldDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OperationResult<List<GetProductFieldDto>>> GetPagedAsync(int take, int skip, CancellationToken cancellationToken = default);
    Task<OperationResult<object>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
