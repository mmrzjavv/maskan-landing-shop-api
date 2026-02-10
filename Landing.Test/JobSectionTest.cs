using System.Net;
using Landing.Application.Common.Models;
using Landing.Application.Features.JobSection;
using Landing.Application.Features.JobSection.DTOs;
using Moq;
namespace Landing.Test;
public class JobSectionTest
{
    [Fact]
    public async Task JobSection_CreateJobSection()
    {
        var mockJobSectionService = new Mock<IJobSection>();
        var jobSectionValues = new JobSectionDto.JobSectionCreateDto
        {
            JobSectionName = "Job Section",
        };
        mockJobSectionService.Setup(x => x.CreateJobSection(jobSectionValues))
            .ReturnsAsync(new OperationResult<object>("CreateJobSection")
                .Succeed("اطلاعات با موفقیت ثبت شد"));
        var jobSectionService = mockJobSectionService.Object;
        var result = await jobSectionService.CreateJobSection(jobSectionValues);
        Assert.NotNull(result);
        Assert.True(result.Success);
    }
    [Fact]
    public async Task JobSection_UpdateJobSection()
    {
        var mockJobSectionService = new Mock<IJobSection>();
        var id = Guid.NewGuid();
        var jobSectionValues = new JobSectionDto.JobSectionUpdateDto
        {
            JobSectionName = "Job Section",
        };
        mockJobSectionService.Setup(x => x.UpdateJobSection(id, jobSectionValues))
            .ReturnsAsync(new OperationResult<object>("UpdateJobSection")
                .Succeed("اطلاعات با موفقیت بروزرسانی شد"));
        var jobSectionService = mockJobSectionService.Object;
        var result = await jobSectionService.UpdateJobSection(id, jobSectionValues);
        Assert.NotNull(result);
        Assert.True(result.Success);
    }
    [Fact]
    public async Task JobSection_DeleteJobSection()
    {
        var mockJobSectionService = new Mock<IJobSection>();
        var id = Guid.NewGuid();
        mockJobSectionService.Setup(x => x.DeleteJobSection(id))
            .ReturnsAsync(new OperationResult<object>("DeleteJobSection")
                .Succeed("اطلاعات با موفقیت حذف شد"));
        var jobSectionService = mockJobSectionService.Object;
        var result = await jobSectionService.DeleteJobSection(id);
        Assert.NotNull(result);
        Assert.True(result.Success);
    }
    [Fact]
    public async Task JobSection_GetJobSection()
    {
        int take = 10;
        int skip = 0;
        var mockJobSectionService = new Mock<IJobSection>();
        mockJobSectionService.Setup(x => x.GetJobSections(skip, take))
            .ReturnsAsync(new OperationResult<JobSectionDto.JobSectionGetDto>("GetJobSections")
                .Succeed("اطلاعات با موفقیت دریافت شد", HttpStatusCode.OK, new JobSectionDto.JobSectionGetDto()));
        var jobSectionService = mockJobSectionService.Object;
        var result = await jobSectionService.GetJobSections(skip, take);
        Assert.NotNull(result);
        Assert.True(result.Success);
    }
}