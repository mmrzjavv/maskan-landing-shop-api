using Landing.Domain.Enums;

namespace Landing.Application.Features.Shop.ProductField.DTOs;

public static class ProductFieldDto
{
    public class CreateProductFieldDto
    {
        public string Name { get; set; } = string.Empty;
        public ProductFieldType Type { get; set; }
        public bool IsRequired { get; set; }
        public string? OptionsJson { get; set; }
    }

    public class UpdateProductFieldDto : CreateProductFieldDto { }

    public class GetProductFieldDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ProductFieldType Type { get; set; }
        public bool IsRequired { get; set; }
        public string? OptionsJson { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
