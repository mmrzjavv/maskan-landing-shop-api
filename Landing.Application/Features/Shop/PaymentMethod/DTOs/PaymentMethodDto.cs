using Landing.Domain.Enums;

namespace Landing.Application.Features.Shop.PaymentMethod.DTOs;

public static class PaymentMethodDto
{
    public class CreatePaymentMethodDto
    {
        public PaymentMethodType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? DisplayText { get; set; }
        public string? AccountHolderName { get; set; }
        public string? CardNumber { get; set; }
        public string? Iban { get; set; }
        public string? GatewayName { get; set; }
        public string? GatewayMerchantId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdatePaymentMethodDto : CreatePaymentMethodDto { }

    public class GetPaymentMethodDto
    {
        public Guid Id { get; set; }
        public PaymentMethodType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public string? DisplayText { get; set; }
        public string? AccountHolderName { get; set; }
        public string? CardNumber { get; set; }
        public string? Iban { get; set; }
        public string? GatewayName { get; set; }
        public string? GatewayMerchantId { get; set; }
        public DateTime CreateDate { get; set; }
    }

    /// <summary>For storefront: only safe display info.</summary>
    public class GetPaymentMethodStorefrontDto
    {
        public Guid Id { get; set; }
        public PaymentMethodType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? SafeDisplayText { get; set; }
    }
}
