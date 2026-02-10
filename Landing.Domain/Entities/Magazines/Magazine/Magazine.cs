using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Accounting.Users;
using Landing.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Landing.Domain.Entities.Magazines.Magazine
{
    [Table("Magazine", Schema = "landing")]
    public class Magazine : BaseEntity
    {
        public string Title { get; init; } = string.Empty;
        public string Text { get; init; } = string.Empty;
        public string? HtmlStyle { get; set; }
        public bool Active { get; init; }
        public int Type { get; set; }
        public Guid? CategoryId { get; set; }
        public Category.MagazineCategory MagazineCategory { get; set; } = null!;
        public Guid UserId { get; init; }
        public User User { get; set; } = null!;
        public ICollection<MagazineImage.MagazineImage> MagazineImages { get; init; } = [];
        public class MagazineConfiguration : IEntityTypeConfiguration<Magazine>
        {
            public void Configure(EntityTypeBuilder<Magazine> builder)
            {
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Title).IsRequired().HasMaxLength(20480);
                builder.Property(x => x.Text).IsRequired();
                builder.Property(x => x.Active).IsRequired();
                builder.Property(x => x.UserId).IsRequired();
                builder.Property(x => x.HtmlStyle).HasMaxLength(50000);
                builder.Property(x => x.Text).IsRequired().HasMaxLength(50000);
                builder.HasMany(x => x.MagazineImages)
                    .WithOne(x => x.Magazine).HasForeignKey(x => x.MagazineId);
            }
        }
    }
}