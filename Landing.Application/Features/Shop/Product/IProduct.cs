using Landing.Application.Common.Models;
using static Landing.Application.Features.Shop.Product.DTOs.ProductDto;

namespace Landing.Application.Features.Shop.Product;

public interface IProduct
{
    Task<OperationResult<GetProductDto>> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default);
    Task<OperationResult<GetProductDto>> UpdateAsync(Guid id, UpdateProductDto dto, CancellationToken cancellationToken = default);
    Task<OperationResult<GetProductDto>> GetByIdAsync(Guid id, bool forStorefront = false, CancellationToken cancellationToken = default);
    Task<OperationResult<ProductListDto>> GetPagedAsync(int take, int skip, string? search = null, Guid? categoryId = null, bool? isActive = true, CancellationToken cancellationToken = default);
    Task<OperationResult<object>> DeleteOrDeactivateAsync(Guid id, bool soft = true, CancellationToken cancellationToken = default);
    Task<OperationResult<List<ProductListDto>>> GetStorefrontListAsync(Guid? categoryId = null, CancellationToken cancellationToken = default);
}
