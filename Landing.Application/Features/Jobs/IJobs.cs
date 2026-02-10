using Landing.Application.Common.Models;
using static Landing.Application.Features.Jobs.DTOs.JobsDto;
namespace Landing.Application.Features.Jobs
{
    public interface IJobs
    {
        Task<OperationResult<object>> CreateJob(CreateJobsDto createJob, Guid userId);
        Task<OperationResult<object>> UpdateJob(Guid jobId,UpdateJobDto updateJobDto);
        Task<OperationResult<object>> DeleteJob(Guid id);
        Task<OperationResult<JobsGetDto>> GetJobs(int take, int skip, Guid? id);
        Task<OperationResult<JobsGetDto>> JobSearrch(JobsSearchDto jobsSearchDto , string? include , int skip, int take);
        Task<OperationResult<int>> JobSearchCount(JobsSearchDto jobsSearchDto, string? include);
        Task<OperationResult<JobsGetDto?>> GetJobById(Guid id);
    }
}