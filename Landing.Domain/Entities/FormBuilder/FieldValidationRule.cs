using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Landing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Landing.Domain.Entities.FormBuilder;

[Table("FieldValidationRules", Schema = "Form")]
public class FieldValidationRule : BaseEntity
{
    public Guid FieldId { get; set; }
    public FormField Field { get; set; } = null!;
    public ValidationRuleType RuleType { get; set; }
    public string? Value { get; set; }

    public class FieldValidationRuleConfiguration : IEntityTypeConfiguration<FieldValidationRule>
    {
        public void Configure(EntityTypeBuilder<FieldValidationRule> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FieldId).IsRequired();
            builder.Property(x => x.RuleType).IsRequired();
            builder.Property(x => x.Value).HasMaxLength(500);
        }
    }
}

