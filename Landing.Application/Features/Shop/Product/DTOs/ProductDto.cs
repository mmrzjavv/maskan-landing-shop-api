using Landing.Domain.Enums;

namespace Landing.Application.Features.Shop.Product.DTOs;

public static class ProductDto
{
    public class CreateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public List<Guid>? CategoryIds { get; set; }
        public List<CustomFieldValueDto>? CustomFieldValues { get; set; }
    }

    public class UpdateProductDto : CreateProductDto
    {
    }

    public class GetProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDate { get; set; }
        public List<Guid> CategoryIds { get; set; } = [];
        public List<CustomFieldDto> CustomFields { get; set; } = [];
        public decimal? CampaignPrice { get; set; }
        public string? CampaignLabel { get; set; }
    }

    public class CustomFieldValueDto
    {
        public Guid FieldId { get; set; }
        public string Value { get; set; } = string.Empty;
    }

    public class CustomFieldDto
    {
        public Guid FieldId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    public class ProductListDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public decimal? CampaignPrice { get; set; }
        public string? CampaignLabel { get; set; }
    }
}
