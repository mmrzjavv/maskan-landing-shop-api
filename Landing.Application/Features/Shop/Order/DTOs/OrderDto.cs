using Landing.Domain.Enums;

namespace Landing.Application.Features.Shop.Order.DTOs;

public static class OrderDto
{
    public class OrderItemDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class GetOrderDto
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public string? GuestEmail { get; set; }
        public string? GuestPhone { get; set; }
        public OrderStatus Status { get; set; }
        public decimal Total { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalTotal { get; set; }
        public string? ShippingAddressJson { get; set; }
        public DateTime CreateDate { get; set; }
        public List<OrderItemDto> Items { get; set; } = [];
    }

    public class UpdateOrderStatusDto
    {
        public OrderStatus Status { get; set; }
    }
}
