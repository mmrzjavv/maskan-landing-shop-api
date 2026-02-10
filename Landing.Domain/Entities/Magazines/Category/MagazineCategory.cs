using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Landing.Domain.Entities.Magazines.Category;
[Table("Category", Schema = "landing")]
public class MagazineCategory : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int MagazineType { get; set; }
    public ICollection<Magazine.Magazine> Magazines { get; set; } = [];
    public class CategoryConfiguration : IEntityTypeConfiguration<MagazineCategory>
    {
        public void Configure(EntityTypeBuilder<MagazineCategory> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(700);
            builder.Property(x => x.Description).HasMaxLength(2000);
            builder.HasMany(x => x.Magazines).WithOne(x => x.MagazineCategory).HasForeignKey(x => x.CategoryId);
        }
    }
}