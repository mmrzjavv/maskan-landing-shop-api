using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Landing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Landing.Domain.Entities.Shop;

[Table("ProductField", Schema = "shop")]
public class ProductField : BaseEntity
{
    public Guid? TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public ProductFieldType Type { get; set; }
    public bool IsRequired { get; set; }
    public string? OptionsJson { get; set; }
    public ICollection<ProductFieldValue> ProductFieldValues { get; set; } = [];

    public class ProductFieldConfiguration : IEntityTypeConfiguration<ProductField>
    {
        public void Configure(EntityTypeBuilder<ProductField> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
            builder.Property(x => x.OptionsJson).HasMaxLength(2000);
        }
    }
}
