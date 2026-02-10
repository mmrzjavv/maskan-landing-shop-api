using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Landing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Landing.Domain.Entities.Shop;

[Table("Order", Schema = "shop")]
public class Order : BaseEntity
{
    public Guid? TenantId { get; set; }
    public Guid? UserId { get; set; }
    public string? GuestEmail { get; set; }
    public string? GuestPhone { get; set; }
    public OrderStatus Status { get; set; }
    public decimal Total { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalTotal { get; set; }
    public string? ShippingAddressJson { get; set; }
    public Guid? PaymentMethodId { get; set; }
    public Guid? DiscountCodeId { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    public DiscountCode? DiscountCode { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = [];
    public ICollection<Payment> Payments { get; set; } = [];

    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Total).HasPrecision(18, 2);
            builder.Property(x => x.DiscountAmount).HasPrecision(18, 2);
            builder.Property(x => x.FinalTotal).HasPrecision(18, 2);
            builder.Property(x => x.ShippingAddressJson).HasMaxLength(2000);
            builder.HasMany(x => x.OrderItems).WithOne(x => x.Order).HasForeignKey(x => x.OrderId);
            builder.HasMany(x => x.Payments).WithOne(x => x.Order).HasForeignKey(x => x.OrderId);
        }
    }
}
