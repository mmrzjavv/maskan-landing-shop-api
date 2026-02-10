using Landing.Application.Common.Models;

namespace Landing.Application.Features.JobSection.DTOs
{
    public class JobSectionDto
    {
        public class JobSectionCreateDto
        {
            public string JobSectionName { get; set; } = string.Empty;
        }
        public class JobSectionUpdateDto
        {
            public string JobSectionName { get; set; } = string.Empty;
        }
        public class JobSectionGetDto : BaseDto
        {
            public string JobSectionName { get; set; } = string.Empty;
        }
        public class JobSectionSearchDto 
        {
            public string? JobSectionName { get; set; } = string.Empty;
        }
    }
}