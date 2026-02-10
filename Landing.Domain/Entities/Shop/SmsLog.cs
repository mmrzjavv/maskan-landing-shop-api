using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Landing.Domain.Entities.Shop;

[Table("SmsLog", Schema = "shop")]
public class SmsLog
{
    public Guid Id { get; set; }
    public Guid SmsCampaignId { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? SentAt { get; set; }
    public SmsCampaign SmsCampaign { get; set; } = null!;

    public class SmsLogConfiguration : IEntityTypeConfiguration<SmsLog>
    {
        public void Configure(EntityTypeBuilder<SmsLog> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Phone).IsRequired().HasMaxLength(20);
            builder.Property(x => x.Status).HasMaxLength(50);
            builder.HasOne(x => x.SmsCampaign).WithMany(x => x.SmsLogs).HasForeignKey(x => x.SmsCampaignId);
        }
    }
}
