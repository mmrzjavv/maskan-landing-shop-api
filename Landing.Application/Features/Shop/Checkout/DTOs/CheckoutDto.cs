namespace Landing.Application.Features.Shop.Checkout.DTOs;

public static class CheckoutDto
{
    public class CartValidateItemDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class CartValidateRequestDto
    {
        public List<CartValidateItemDto> Items { get; set; } = [];
    }

    public class CartValidateItemResultDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int RequestedQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class CartValidateResultDto
    {
        public List<CartValidateItemResultDto> Items { get; set; } = [];
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal Total { get; set; }
        public bool AllAvailable { get; set; }
    }

    public class CheckoutRequestDto
    {
        public List<CartValidateItemDto> Items { get; set; } = [];
        public string? DiscountCode { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public string? GuestEmail { get; set; }
        public string? GuestPhone { get; set; }
        public string? GuestName { get; set; }
        public string? ShippingAddressJson { get; set; }
        public Guid? UserId { get; set; }
    }

    public class CheckoutResultDto
    {
        public Guid OrderId { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal FinalTotal { get; set; }
        public string? PaymentGatewayUrl { get; set; }
        public string? PendingTransferDisplayText { get; set; }
    }
}
