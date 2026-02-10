using System.ComponentModel.DataAnnotations.Schema;
using Landing.Domain.Entities.Accounting.Users;
using Landing.Domain.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Landing.Domain.Entities.Job.Jobs
{
    [Table("Job", Schema = "landing")]
    public class Job : BaseEntity
    {
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string Requirement { get; init; } = string.Empty;
        public bool Active { get; init; }
        public Guid JobSectionId { get; set; }
        public JobSection.JobSection Jobsection { get; set; } = null!;
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<JobRequest.JobRequest> JobRequests { get; init; } = [];
        public class JobConfiguration : IEntityTypeConfiguration<Job>
        {
            public void Configure(EntityTypeBuilder<Job> builder)
            {
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
                builder.Property(x => x.Description).IsRequired().HasMaxLength(5000);
                builder.Property(x => x.Requirement).IsRequired().HasMaxLength(5000);
                builder.Property(x => x.Active).IsRequired();
                builder.Property(x => x.JobSectionId).IsRequired();
            }
        }
    }
}