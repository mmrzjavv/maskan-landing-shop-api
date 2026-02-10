using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Landing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Landing.Domain.Entities.FormBuilder;

[Table("FormFields", Schema = "Form")]
public class FormField : BaseEntity
{
    public Guid FormId { get; set; }
    public Form Form { get; set; } = null!;
    public string Label { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public FieldType FieldType { get; set; }
    public bool IsRequired { get; set; }
    public string? OptionsJson { get; set; }
    public int Order { get; set; }
    public ICollection<FieldValidationRule> ValidationRules { get; set; } = [];

    public class FormFieldConfiguration : IEntityTypeConfiguration<FormField>
    {
        public void Configure(EntityTypeBuilder<FormField> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FormId).IsRequired();
            builder.Property(x => x.Label).IsRequired().HasMaxLength(500);
            builder.Property(x => x.FieldName).IsRequired().HasMaxLength(200);
            builder.Property(x => x.FieldType).IsRequired();
            builder.Property(x => x.IsRequired).IsRequired();
            builder.Property(x => x.OptionsJson).HasMaxLength(2000);
            builder.Property(x => x.Order).IsRequired();
            
            builder.HasIndex(x => new { x.FormId, x.FieldName }).IsUnique();
            
            builder.HasMany(x => x.ValidationRules)
                .WithOne(v => v.Field)
                .HasForeignKey(v => v.FieldId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

