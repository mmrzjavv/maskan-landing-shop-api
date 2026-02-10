using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Landing.Domain.Entities.FormBuilder;

[Table("FormValues", Schema = "Form")]
public class FormValue : BaseEntity
{
    public Guid SubmissionId { get; set; }
    public FormSubmission Submission { get; set; } = null!;
    public string FieldName { get; set; } = string.Empty;
    public string? Value { get; set; }

    public class FormValueConfiguration : IEntityTypeConfiguration<FormValue>
    {
        public void Configure(EntityTypeBuilder<FormValue> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.SubmissionId).IsRequired();
            builder.Property(x => x.FieldName).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Value).HasMaxLength(5000);
            
            builder.HasIndex(x => new { x.SubmissionId, x.FieldName });
        }
    }
}

