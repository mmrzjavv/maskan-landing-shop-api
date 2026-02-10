using Landing.Application.Common.Models;
using static Landing.Application.Features.JobSection.DTOs.JobSectionDto;
namespace Landing.Application.Features.JobSection
{
    public interface IJobSection
    {
        Task<OperationResult<object>> CreateJobSection(JobSectionCreateDto jobSection);
        Task<OperationResult<object>> UpdateJobSection(Guid jobSectionId,JobSectionUpdateDto jobSection);
        Task<OperationResult<object>> DeleteJobSection(Guid jobSectionId);
        Task<OperationResult<JobSectionGetDto>> GetJobSections(int skip , int take);
        Task<OperationResult<JobSectionGetDto>> JobSectionSearch(JobSectionSearchDto jobSectionSearchDto , string? include , int skip, int take);
        Task<OperationResult<int>> JobSectionSearchCount(JobSectionSearchDto jobSectionSearchDto, string? include);
    }
}