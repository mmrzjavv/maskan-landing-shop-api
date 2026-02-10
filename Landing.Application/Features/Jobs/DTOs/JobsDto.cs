using Landing.Application.Common.Models;

namespace Landing.Application.Features.Jobs.DTOs
{
    public class JobsDto
    {
        public class CreateJobsDto
        {
            public string Title { get; init; } = string.Empty;
            public string Description { get; init; } = string.Empty;
            public string Requirement { get; init; } = string.Empty;
            public bool Active { get; init; }
            public Guid JobSectionId { get; set; }
        }
        public class UpdateJobDto
        {
            public string Title { get; init; } = string.Empty;
            public string Description { get; init; } = string.Empty;
            public string Requirement { get; init; } = string.Empty;
            public bool Active { get; init; }
            public Guid JobSectionId { get; set; }
        }
        public class JobsGetDto : BaseDto
        {
            public string Title { get; init; } = string.Empty;
            public string Description { get; init; } = string.Empty;
            public string Requirement { get; init; } = string.Empty;
            public bool Active { get; init; }
            public Guid JobSectionId { get; set; }
            public string JobSection { get; set; } = string.Empty;
        }
        public class JobsSearchDto
        {
            public Guid? Id { get; set; }
            public string? Title { get; init; } = string.Empty;
            public string? Description { get; init; } = string.Empty;
            public string? Requirement { get; init; } = string.Empty;
            public bool? Active { get; init; }
            public Guid? JobSectionId { get; set; }
            public DateTime? CreateDate { get; set; }
        }
    }
}