using Landing.Application.Common.Models;
using Microsoft.AspNetCore.Http;

namespace Landing.Application.Features.JobRequest.DTOs
{
    public class JobRequestDto
    {
        public class CreateJobRequestDto
        {
            public string ApplicantFullName { get; init; } = string.Empty;
            public string ApplicantMobileNumber { get; init; } = string.Empty;
            public string? ApplicantMail { get; init; }
            public string? ApplicantDescription { get; init; }
            public required IFormFile ApplicantResume { get; init; }
            public Guid? JobId { get; set; }
        }
        public class JobRequestGetDto : BaseDto
        {
            public string ApplicantFullName { get; init; } = string.Empty;
            public string ApplicantMobileNumber { get; init; } = string.Empty;
            public string? ApplicantMail { get; init; }
            public string? ApplicantDescription { get; init; }
            public string ApplicantResume { get; init; } = string.Empty;
            public Guid? JobId { get; set; }
            public Domain.Entities.Job.Jobs.Job? Job { get; set; }
            public int State { get; set; }
        }
        public class JobRequestSearchDto
        {
            public Guid? Id { get; set; }
            public string? ApplicantName { get; init; } = string.Empty;
            public string? ApplicantLastname { get; init; } = string.Empty;
            public string? ApplicantMobileNumber { get; init; } = string.Empty;
            public string? ApplicantMail { get; init; } = string.Empty;
            public string? ApplicantDescription { get; init; } = string.Empty;
            public Guid? JobId { get; set; }
            public int? State { get; set; }
            public DateTime? CreateDate { get; set; }
        }
    }
}