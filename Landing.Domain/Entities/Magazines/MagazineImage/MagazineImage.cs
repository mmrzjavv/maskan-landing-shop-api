using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Landing.Domain.Entities.Magazines.MagazineImage
{
    [Table("MagazineImage", Schema = "landing")]
    public class MagazineImage : BaseEntity
    {
        public string ImageAddress { get; init; } = string.Empty;
        public Guid MagazineId { get; set; }
        public Magazine.Magazine Magazine { get; set; } = null!;
        public class MagazineImageConfiguration : IEntityTypeConfiguration<MagazineImage>
        {
            public void Configure(EntityTypeBuilder<MagazineImage> builder)
            {
                builder.HasKey(x => x.Id);
                builder.Property(x => x.ImageAddress).IsRequired();
                builder.Property(x => x.MagazineId).IsRequired();
            }
        }
    }
}