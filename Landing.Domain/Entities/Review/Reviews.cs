using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Landing.Domain.Entities.Review;
[Table("Reviews", Schema = "landing")]
public class Reviews : BaseEntity
{
    public string Fullname { get; set; } = string.Empty;
    public string? Mobile { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? Answer { get; set; }
    public decimal Rate { get; set; }
    public bool IsAccept { get; set; }
    public class ReviewConfiguration : IEntityTypeConfiguration<Reviews>
    {
        public void Configure(EntityTypeBuilder<Reviews> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Fullname).IsRequired().HasMaxLength(400);
            builder.Property(x => x.Text).IsRequired().HasMaxLength(5000);
            builder.Property(x => x.Rate).IsRequired();
            builder.Property(x => x.IsAccept).IsRequired();
            builder.Property(x => x.Mobile).HasMaxLength(15);
            builder.Property(x => x.Answer).HasMaxLength(10000);
        }
    }
}