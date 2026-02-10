using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Landing.Domain.Entities.Shop;

[Table("OtpRecord", Schema = "shop")]
public class OtpRecord
{
    public Guid Id { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public int Attempts { get; set; }
    public DateTime CreatedAt { get; set; }

    public class OtpRecordConfiguration : IEntityTypeConfiguration<OtpRecord>
    {
        public void Configure(EntityTypeBuilder<OtpRecord> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Phone).IsRequired().HasMaxLength(20);
            builder.Property(x => x.Code).IsRequired().HasMaxLength(10);
            builder.HasIndex(x => x.Phone);
        }
    }
}
