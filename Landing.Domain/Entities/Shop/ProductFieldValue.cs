using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Landing.Domain.Entities.Shop;

[Table("ProductFieldValue", Schema = "shop")]
public class ProductFieldValue
{
    public Guid ProductId { get; set; }
    public Guid ProductFieldId { get; set; }
    public string Value { get; set; } = string.Empty;
    public Product Product { get; set; } = null!;
    public ProductField ProductField { get; set; } = null!;

    public class ProductFieldValueConfiguration : IEntityTypeConfiguration<ProductFieldValue>
    {
        public void Configure(EntityTypeBuilder<ProductFieldValue> builder)
        {
            builder.HasKey(x => new { x.ProductId, x.ProductFieldId });
            builder.Property(x => x.Value).IsRequired().HasMaxLength(500);
            builder.HasOne(x => x.Product).WithMany(x => x.FieldValues).HasForeignKey(x => x.ProductId);
            builder.HasOne(x => x.ProductField).WithMany(x => x.ProductFieldValues).HasForeignKey(x => x.ProductFieldId);
        }
    }
}
