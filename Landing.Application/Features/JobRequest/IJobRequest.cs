using Landing.Application.Common.Models;
using static Landing.Application.Features.JobRequest.DTOs.JobRequestDto;
namespace Landing.Application.Features.JobRequest
{
    public interface IJobRequest
    {
        Task<OperationResult<object>> CreateJobRequest(CreateJobRequestDto create);
        Task<OperationResult<JobRequestGetDto>> GetJobRequests(int take, int skip);
        Task<OperationResult<EnumValueDto>> GetJobRequestState();
        Task<OperationResult<JobRequestGetDto?>> GetJobRequestById(Guid id);
        Task<OperationResult<object>> UpdateJobRequestState(Guid jobRequestId, int state);
        Task<OperationResult<JobRequestGetDto>> JobRequestSearch(JobRequestSearchDto request  , string? include , int skip, int take);
        Task<OperationResult<int>> JobRequestSearchCount(JobRequestSearchDto request, string? include);
    }
}