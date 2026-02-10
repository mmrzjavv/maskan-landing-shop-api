using Landing.Application.Features.Shop.Order;
using Landing.Domain.Entities.Shop;
using Landing.Domain.Enums;
using Landing.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Landing.Infrastructure.Data.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly LandingContext _context;

    public OrderRepository(LandingContext context)
    {
        _context = context;
    }

    public async Task<Order?> GetByIdWithItemsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Orders.AsNoTracking().Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<(List<Order> Items, int Total)> GetPagedAsync(int skip, int take, OrderStatus? status, DateTime? from, DateTime? to, Guid? userId, CancellationToken cancellationToken = default)
    {
        var query = _context.Orders.AsNoTracking().Include(o => o.OrderItems).AsQueryable();
        if (userId.HasValue) query = query.Where(o => o.UserId == userId);
        if (status.HasValue) query = query.Where(o => o.Status == status.Value);
        if (from.HasValue) query = query.Where(o => o.CreateDate >= from);
        if (to.HasValue) query = query.Where(o => o.CreateDate <= to.Value);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(o => o.CreateDate).Skip(skip).Take(take).ToListAsync(cancellationToken);
        return (items, total);
    }
}
