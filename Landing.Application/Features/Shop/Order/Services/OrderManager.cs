using System.Net;
using Landing.Application.Common.Models;
using Landing.Domain.Enums;
using Landing.Domain.Interfaces.Repositories;
using static Landing.Application.Features.Shop.Order.DTOs.OrderDto;

namespace Landing.Application.Features.Shop.Order.Services;

public class OrderManager : IOrder
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderRepository _orderRepo;

    public OrderManager(IUnitOfWork unitOfWork, IOrderRepository orderRepo)
    {
        _unitOfWork = unitOfWork;
        _orderRepo = orderRepo;
    }

    public async Task<OperationResult<GetOrderDto>> GetByIdAsync(Guid id, bool forAdmin = false, Guid? userId = null, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetOrderDto>("GetOrder");
        try
        {
            var order = await _orderRepo.GetByIdWithItemsAsync(id, cancellationToken);
            if (order == null) return op.Failed("Order not found", HttpStatusCode.NotFound);
            if (!forAdmin && userId != order.UserId && order.UserId.HasValue) return op.Failed("Forbidden", HttpStatusCode.Forbidden);
            var dto = Map(order);
            return op.Succeed("OK", HttpStatusCode.OK, dto);
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading order", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<GetOrderDto>>> GetPagedAsync(int take, int skip, OrderStatus? status = null, DateTime? from = null, DateTime? to = null, Guid? userId = null, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<List<GetOrderDto>>("GetOrders");
        try
        {
            var (items, _) = await _orderRepo.GetPagedAsync(skip, take, status, from, to, userId, cancellationToken);
            var dtos = items.Select(Map).ToList();
            return op.Succeed("OK", HttpStatusCode.OK, dtos);
        }
        catch (Exception ex)
        {
            return op.Failed("Error listing orders", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> UpdateStatusAsync(Guid id, OrderStatus status, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<object>("UpdateOrderStatus");
        try
        {
            var order = await _unitOfWork.GetAsync<Domain.Entities.Shop.Order>(o => o.Id == id, false);
            if (order == null) return op.Failed("Order not found", HttpStatusCode.NotFound);
            order.Status = status;
            order.ModifyDate = DateTime.UtcNow;
            await _unitOfWork.UpdateAsync(order);
            return op.Succeed("OK");
        }
        catch (Exception ex)
        {
            return op.Failed("Error updating status", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    private static GetOrderDto Map(Domain.Entities.Shop.Order o)
    {
        return new GetOrderDto
        {
            Id = o.Id,
            UserId = o.UserId,
            GuestEmail = o.GuestEmail,
            GuestPhone = o.GuestPhone,
            Status = o.Status,
            Total = o.Total,
            DiscountAmount = o.DiscountAmount,
            FinalTotal = o.FinalTotal,
            ShippingAddressJson = o.ShippingAddressJson,
            CreateDate = o.CreateDate,
            Items = o.OrderItems.Select(i => new OrderItemDto { ProductId = i.ProductId, ProductName = i.ProductNameSnapshot, Quantity = i.Quantity, UnitPrice = i.UnitPrice, LineTotal = i.UnitPrice * i.Quantity }).ToList()
        };
    }
}
