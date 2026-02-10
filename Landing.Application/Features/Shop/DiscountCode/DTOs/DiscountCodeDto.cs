using Landing.Domain.Enums;

namespace Landing.Application.Features.Shop.DiscountCode.DTOs;

public static class DiscountCodeDto
{
    public class CreateDiscountCodeDto
    {
        public string Code { get; set; } = string.Empty;
        public DiscountCodeType Type { get; set; }
        public decimal Value { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public decimal? MinOrderAmount { get; set; }
        public int? MaxUses { get; set; }
        public bool OncePerUser { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateDiscountCodeDto : CreateDiscountCodeDto { }

    public class GetDiscountCodeDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public DiscountCodeType Type { get; set; }
        public decimal Value { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public decimal? MinOrderAmount { get; set; }
        public int? MaxUses { get; set; }
        public int UsedCount { get; set; }
        public bool OncePerUser { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
