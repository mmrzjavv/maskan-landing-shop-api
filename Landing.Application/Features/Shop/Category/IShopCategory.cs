using Landing.Application.Common.Models;
using static Landing.Application.Features.Shop.Category.DTOs.CategoryDto;

namespace Landing.Application.Features.Shop.Category;

public interface IShopCategory
{
    Task<OperationResult<GetCategoryDto>> CreateAsync(CreateCategoryDto dto, CancellationToken cancellationToken = default);
    Task<OperationResult<GetCategoryDto>> UpdateAsync(Guid id, UpdateCategoryDto dto, CancellationToken cancellationToken = default);
    Task<OperationResult<GetCategoryDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OperationResult<List<GetCategoryDto>>> GetTreeAsync(bool activeOnly = false, CancellationToken cancellationToken = default);
    Task<OperationResult<List<GetCategoryDto>>> GetFlatAsync(bool activeOnly = false, CancellationToken cancellationToken = default);
    Task<OperationResult<object>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
