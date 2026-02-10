using Landing.Application.Common.Models;
using Landing.Domain.Enums;
using static Landing.Application.Features.Shop.Order.DTOs.OrderDto;

namespace Landing.Application.Features.Shop.Order;

public interface IOrder
{
    Task<OperationResult<GetOrderDto>> GetByIdAsync(Guid id, bool forAdmin = false, Guid? userId = null, CancellationToken cancellationToken = default);
    Task<OperationResult<List<GetOrderDto>>> GetPagedAsync(int take, int skip, OrderStatus? status = null, DateTime? from = null, DateTime? to = null, Guid? userId = null, CancellationToken cancellationToken = default);
    Task<OperationResult<object>> UpdateStatusAsync(Guid id, OrderStatus status, CancellationToken cancellationToken = default);
}
