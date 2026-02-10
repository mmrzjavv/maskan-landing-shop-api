using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Landing.Domain.Entities.FormBuilder;

[Table("FormSubmissions", Schema = "Form")]
public class FormSubmission : BaseEntity
{
    public Guid FormId { get; set; }
    public Form Form { get; set; } = null!;
    [Column(TypeName = "timestamp with time zone")]
    public DateTime SubmittedAt { get; set; }
    public ICollection<FormValue> Values { get; set; } = [];

    public class FormSubmissionConfiguration : IEntityTypeConfiguration<FormSubmission>
    {
        public void Configure(EntityTypeBuilder<FormSubmission> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FormId).IsRequired();
            builder.Property(x => x.SubmittedAt).IsRequired();
            
            builder.HasMany(x => x.Values)
                .WithOne(v => v.Submission)
                .HasForeignKey(v => v.SubmissionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

