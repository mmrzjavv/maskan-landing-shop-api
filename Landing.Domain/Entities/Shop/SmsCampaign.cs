using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Landing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Landing.Domain.Entities.Shop;

[Table("SmsCampaign", Schema = "shop")]
public class SmsCampaign : BaseEntity
{
    public Guid? TenantId { get; set; }
    public string Message { get; set; } = string.Empty;
    public SmsTargetType TargetType { get; set; }
    public string? FiltersJson { get; set; }
    public int TotalRecipients { get; set; }
    public int SentCount { get; set; }
    public int FailedCount { get; set; }
    public SmsCampaignStatus Status { get; set; }
    public ICollection<SmsLog> SmsLogs { get; set; } = [];

    public class SmsCampaignConfiguration : IEntityTypeConfiguration<SmsCampaign>
    {
        public void Configure(EntityTypeBuilder<SmsCampaign> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Message).IsRequired().HasMaxLength(1000);
            builder.Property(x => x.FiltersJson).HasMaxLength(2000);
        }
    }
}
