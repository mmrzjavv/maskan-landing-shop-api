using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Landing.Domain.Entities.Shop;

[Table("CampaignProduct", Schema = "shop")]
public class CampaignProduct
{
    public Guid CampaignId { get; set; }
    public Guid ProductId { get; set; }
    public Campaign Campaign { get; set; } = null!;
    public Product Product { get; set; } = null!;

    public class CampaignProductConfiguration : IEntityTypeConfiguration<CampaignProduct>
    {
        public void Configure(EntityTypeBuilder<CampaignProduct> builder)
        {
            builder.HasKey(x => new { x.CampaignId, x.ProductId });
            builder.HasOne(x => x.Campaign).WithMany(x => x.CampaignProducts).HasForeignKey(x => x.CampaignId);
            builder.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId);
        }
    }
}
