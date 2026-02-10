using Landing.Domain.Entities.Shop;
using Landing.Domain.Enums;

namespace Landing.Application.Features.Shop.Order;

public interface IOrderRepository
{
    Task<Domain.Entities.Shop.Order?> GetByIdWithItemsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(List<Domain.Entities.Shop.Order> Items, int Total)> GetPagedAsync(int skip, int take, OrderStatus? status, DateTime? from, DateTime? to, Guid? userId, CancellationToken cancellationToken = default);
}
