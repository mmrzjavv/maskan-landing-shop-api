using Landing.Application.Common.Models;
using Landing.Application.Features.JobRequest;
using Landing.Application.Features.JobRequest.DTOs;
using Moq;
namespace Landing.Test;
public class JobRequestTests
{
    [Fact]
    public async Task JobRequest_Create()
    {
        var mockJobRequestService = new Mock<IJobRequest>();
        var jobRequestValues = new JobRequestDto.CreateJobRequestDto()
        {
            ApplicantFullName = "ApplicantFullName",
            ApplicantMobileNumber = "ApplicantMobileNumber",
            ApplicantDescription = "ApplicantDescription",
            ApplicantResume = null,
            JobId = Guid.NewGuid(),
        };
        mockJobRequestService.Setup(x => x.CreateJobRequest(jobRequestValues))
            .ReturnsAsync(new OperationResult<object>("CreateJobRequest")
                .Succeed("اطلاعات با موفقیت ثبت شد"));
        var jobRequestService = mockJobRequestService.Object;
        var result = await jobRequestService.CreateJobRequest(jobRequestValues);
        Assert.NotNull(result);
        Assert.True(result.Success);
    }
    [Fact]
    public async Task JobRequest_UpdateState()
    {
        var mockJobRequestService = new Mock<IJobRequest>();
        var stateId = 1;
        var jobRequestId = Guid.NewGuid();
        mockJobRequestService.Setup(x => x.UpdateJobRequestState(jobRequestId, stateId))
            .ReturnsAsync(new OperationResult<object>("UpdateJobRequest")
                .Succeed("اطلاعات با موفقیت بروزرسانی شد"));
        var jobRequestService = mockJobRequestService.Object;
        var updateJobRequest = await jobRequestService.UpdateJobRequestState(jobRequestId, stateId);
        Assert.NotNull(updateJobRequest);
        Assert.True(updateJobRequest.Success);
    }
}