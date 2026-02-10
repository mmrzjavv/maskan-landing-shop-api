using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Landing.Domain.Entities.FaqType;
[Table("FaqType", Schema = "landing")]
public class FaqType : BaseEntity
{
    public string DisplayName { get; init; } = string.Empty;
    public ICollection<Faq.Faq> Faqs { get; init; } = [];
    public class FaqTypeConfiguration : IEntityTypeConfiguration<FaqType>
    {
        public void Configure(EntityTypeBuilder<FaqType> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.DisplayName).IsRequired().HasMaxLength(1024);
            builder.HasMany(x => x.Faqs).WithOne(c => c.FaqType).HasForeignKey(w => w.FaqTypeId);
        }
    }
}