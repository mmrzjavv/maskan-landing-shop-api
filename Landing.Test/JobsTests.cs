using System.Net;
using Landing.Application.Common.Models;
using Landing.Application.Features.Jobs;
using Landing.Application.Features.Jobs.DTOs;
using Moq;
namespace Landing.Test;
public class JobsTests
{
    [Fact]
    public async Task Job_Create()
    {
        var mockJobService = new Mock<IJobs>();
        var id = Guid.NewGuid();
        var jobValues = new JobsDto.CreateJobsDto()
        {
            Title = "Test",
            Description = "Test",
            Requirement = "Test",
            JobSectionId = Guid.NewGuid()
        };
        mockJobService.Setup(x => x.CreateJob(jobValues, id))
            .ReturnsAsync(new OperationResult<object>("CreateJob")
                .Succeed("اطلاعات باموفقیت ذخیره شد"));
        var jobService = mockJobService.Object;
        var result = await jobService.CreateJob(jobValues, id);
        Assert.True(result.Success);
        Assert.NotNull(result);
    }
    [Fact]
    public async Task Job_Update()
    {
        var mockJobService = new Mock<IJobs>();
        var id = Guid.NewGuid();
        var jobValues = new JobsDto.UpdateJobDto()
        {
            Title = "Test",
            Description = "Test",
            Requirement = "Test",
            JobSectionId = Guid.NewGuid(),
            Active = true
        };
        mockJobService.Setup(x => x.UpdateJob(id, jobValues))
            .ReturnsAsync(new OperationResult<object>("UpdateJob")
                .Succeed("اطلاعات با موفقیت بروزرسانی شد"));
        var jobService = mockJobService.Object;
        var result = await jobService.UpdateJob(id, jobValues);
        Assert.True(result.Success);
        Assert.NotNull(result);
    }
    [Fact]
    public async Task Job_Delete()
    {
        var mockJobService = new Mock<IJobs>();
        var id = Guid.NewGuid();
        mockJobService.Setup(x => x.DeleteJob(id))
            .ReturnsAsync(new OperationResult<object>("DeleteJob")
                .Succeed("اطلاعات با موفقیت حذف شد"));
        var jobService = mockJobService.Object;
        var result = await jobService.DeleteJob(id);
        Assert.NotNull(result);
        Assert.True(result.Success);
    }
    [Fact]
    public async Task Job_Get()
    {
        var mockJobService = new Mock<IJobs>();
        var pageNumber = 1;
        var pageSize = 10;
        var id = Guid.NewGuid();
        mockJobService.Setup(x => x.GetJobs(pageNumber, pageSize, id))
            .ReturnsAsync(new OperationResult<JobsDto.JobsGetDto>("GetJobs")
                .Succeed("اطلاعات با موفقیت دریافت شد", HttpStatusCode.OK, new JobsDto.JobsGetDto()));
        var jobService = mockJobService.Object;
        var result = await jobService.GetJobs(pageNumber, pageSize, id);
        Assert.True(result.Success);
        Assert.NotNull(result);
    }
}