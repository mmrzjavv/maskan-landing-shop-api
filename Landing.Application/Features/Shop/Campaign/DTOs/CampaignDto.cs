using Landing.Domain.Enums;

namespace Landing.Application.Features.Shop.Campaign.DTOs;

public static class CampaignDto
{
    public class CreateCampaignDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public CampaignType Type { get; set; }
        public decimal Value { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateCampaignDto : CreateCampaignDto { }

    public class GetCampaignDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public CampaignType Type { get; set; }
        public decimal Value { get; set; }
        public bool IsActive { get; set; }
        public List<Guid> ProductIds { get; set; } = [];
        public DateTime CreateDate { get; set; }
    }

    public class CampaignProductDto
    {
        public Guid ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal? PriceAfterDiscount { get; set; }
        public string? Label { get; set; }
    }
}
