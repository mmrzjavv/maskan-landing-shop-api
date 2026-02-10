using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Landing.Domain.Entities.Job.JobSection
{
    [Table("JobSection", Schema = "landing")]
    public class JobSection : BaseEntity
    {
        public string Name { get; init; }= string.Empty;
        public ICollection<Jobs.Job> Job { get; init; } = [];
        public class JobSectionConfiguration : IEntityTypeConfiguration<JobSection>
        {
            public void Configure(EntityTypeBuilder<JobSection> builder)
            {
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Name).IsRequired().HasMaxLength(300);
                builder.HasMany(x => x.Job)
                    .WithOne(x => x.Jobsection)
                    .HasForeignKey(x => x.JobSectionId);
            }
        }
    }
}