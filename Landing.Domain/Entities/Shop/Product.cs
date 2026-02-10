using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Landing.Domain.Entities.Shop;

[Table("Product", Schema = "shop")]
public class Product : BaseEntity
{
    public Guid? TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<ProductCategory> ProductCategories { get; set; } = [];
    public ICollection<ProductFieldValue> FieldValues { get; set; } = [];

    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(300);
            builder.Property(x => x.Slug).IsRequired().HasMaxLength(350);
            builder.Property(x => x.Description).HasMaxLength(4000);
            builder.Property(x => x.Price).HasPrecision(18, 2);
            builder.Property(x => x.ImageUrl).HasMaxLength(1000);
            builder.HasIndex(x => new { x.TenantId, x.Slug }).IsUnique();
        }
    }
}
