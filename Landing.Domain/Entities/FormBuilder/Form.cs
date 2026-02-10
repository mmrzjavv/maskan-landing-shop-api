using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Landing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Landing.Domain.Entities.FormBuilder;

[Table("Forms", Schema = "Form")]
public class Form : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public FormCategory Category { get; set; }
    public string? Image { get; set; }
    public bool IsSupplementary { get; set; }
    public ICollection<FormField> Fields { get; set; } = [];
    public ICollection<FormSubmission> Submissions { get; set; } = [];

    public class FormConfiguration : IEntityTypeConfiguration<Form>
    {
        public void Configure(EntityTypeBuilder<Form> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(500);
            builder.Property(x => x.Description).HasMaxLength(2000);
            builder.Property(x => x.Category).IsRequired();
            builder.Property(x => x.Image).HasMaxLength(1000);
            builder.Property(x => x.IsSupplementary).IsRequired();
            
            builder.HasMany(x => x.Fields)
                .WithOne(f => f.Form)
                .HasForeignKey(f => f.FormId)
                .OnDelete(DeleteBehavior.Cascade);
            
            builder.HasMany(x => x.Submissions)
                .WithOne(s => s.Form)
                .HasForeignKey(s => s.FormId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

