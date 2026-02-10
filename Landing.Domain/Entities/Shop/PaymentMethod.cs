using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Landing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Landing.Domain.Entities.Shop;

[Table("PaymentMethod", Schema = "shop")]
public class PaymentMethod : BaseEntity
{
    public Guid? TenantId { get; set; }
    public PaymentMethodType Type { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public string? DisplayText { get; set; }
    public string? AccountHolderName { get; set; }
    public string? CardNumber { get; set; }
    public string? Iban { get; set; }
    public string? GatewayName { get; set; }
    public string? GatewayMerchantId { get; set; }
    public ICollection<Order> Orders { get; set; } = [];

    public class PaymentMethodConfiguration : IEntityTypeConfiguration<PaymentMethod>
    {
        public void Configure(EntityTypeBuilder<PaymentMethod> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.Property(x => x.DisplayText).HasMaxLength(500);
            builder.Property(x => x.AccountHolderName).HasMaxLength(200);
            builder.Property(x => x.CardNumber).HasMaxLength(50);
            builder.Property(x => x.Iban).HasMaxLength(50);
            builder.Property(x => x.GatewayName).HasMaxLength(100);
            builder.Property(x => x.GatewayMerchantId).HasMaxLength(200);
        }
    }
}
