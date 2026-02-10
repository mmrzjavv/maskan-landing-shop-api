using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Accounting.Users;
using Landing.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Landing.Domain.Entities.Faq;
[Table("Faq", Schema = "landing")]
public class Faq : BaseEntity
{
    public string FaqTitle { get; init; } = string.Empty;
    public string FaqAnswer { get; init; } = string.Empty;
    public bool Active { get; init; }
    public Guid FaqTypeId { get; set; }
    public FaqType.FaqType FaqType { get; set; } = null!;
    public User User { get; set; } = null!;
    public Guid UserId { get; set; }
    public class FaqConfiguration : IEntityTypeConfiguration<Faq>
    {
        public void Configure(EntityTypeBuilder<Faq> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FaqTitle).IsRequired().HasMaxLength(5000);
            builder.Property(x => x.FaqAnswer).IsRequired().HasMaxLength(20000);
            builder.Property(x => x.Active).IsRequired();
            builder.Property(x => x.UserId).IsRequired();
        }
    }
}