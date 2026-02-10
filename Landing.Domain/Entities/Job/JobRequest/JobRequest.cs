using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Landing.Domain.Entities.Job.JobRequest
{
    [Table("JobRequest", Schema = "landing")]
    public class JobRequest : BaseEntity
    {
        public string ApplicantFullName { get; init; } = string.Empty;
        public string ApplicantMobileNumber { get; init; } = string.Empty;
        public string? ApplicantMail { get; init; }
        public string? ApplicantDescription { get; init; }
        public string ApplicantResume { get; init; } = string.Empty;
        public int State { get; init; }
        public Guid? JobId { get; set; }
        public Job.Jobs.Job Job { get; set; } = null!;
        public class JobRequestConfiguration : IEntityTypeConfiguration<JobRequest>
        {
            public void Configure(EntityTypeBuilder<JobRequest> builder)
            {
                builder.HasKey(x => x.Id);
                builder.Property(x => x.ApplicantFullName).IsRequired().HasMaxLength(500);
                builder.Property(x => x.ApplicantMobileNumber).IsRequired().HasMaxLength(13);
                builder.Property(x => x.ApplicantMail).HasMaxLength(50);
                builder.Property(x => x.ApplicantDescription).IsRequired().HasMaxLength(200);
                builder.Property(x => x.ApplicantDescription).HasMaxLength(50000);
            }
        }
    }
}