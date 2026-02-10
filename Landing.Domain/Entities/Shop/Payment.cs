using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Landing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Landing.Domain.Entities.Shop;

[Table("Payment", Schema = "shop")]
public class Payment : BaseEntity
{
    public Guid OrderId { get; set; }
    public decimal Amount { get; set; }
    public string? Gateway { get; set; }
    public string? GatewayRef { get; set; }
    public PaymentStatus Status { get; set; }
    public Order Order { get; set; } = null!;

    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Amount).HasPrecision(18, 2);
            builder.Property(x => x.Gateway).HasMaxLength(100);
            builder.Property(x => x.GatewayRef).HasMaxLength(500);
        }
    }
}
