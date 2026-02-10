using Carter;
using Carter.OpenApi;
using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Features.Jobs;
using Landing.Domain.Enums;
using Landing.Infrastructure.Identity.TokenHandler;
using Microsoft.AspNetCore.Mvc;
using static Landing.Application.Features.Jobs.DTOs.JobsDto;

namespace Landing.Api.Endpoint.Modules;

public class JobsEndpoints : ICarterModule
{
    private string GetCurrentUserId(HttpContext httpContext)
    {
        return httpContext.Items["UserId"]?.ToString() ?? "Anonymous";
    }

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/jobs")
            .WithTags("Jobs")
            .IncludeInOpenApi();

        group.MapPost("/", CreateJob).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.HumanResources.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapPut("/{id}", UpdateJob).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.HumanResources.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapDelete("/{id}", DeleteJob).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.HumanResources.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapGet("/", GetJobs).AllowAnonymous();
        group.MapGet("/{id}", GetJobById).AllowAnonymous();
        group.MapGet("/search", JobsSearch).AllowAnonymous();
        group.MapGet("/search/count", JobsSearchCount).AllowAnonymous();
    }

    private IResult HandleResult(dynamic result)
    {
        return !result.Success 
            ? Results.Json(result, statusCode: (int)result.Status) 
            : Results.Ok(result);
    }


    private async Task<IResult> CreateJob(
        [FromServices] IJobs jobsService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] CreateJobsDto createJob)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        var claim = httpContextAccessor.HttpContext!.User.Claims.GetClaimData();
        loggingService.LogUserActivity(currentUserId, "CreateJob", "Job", null, $"Title: {createJob.Title}, JobSectionId: {createJob.JobSectionId}");
        
        var result = await jobsService.CreateJob(createJob, claim.Id);
        return HandleResult(result);
    }

    private async Task<IResult> UpdateJob(
        [FromServices] IJobs jobsService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] UpdateJobDto updateJobDto, 
        Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "UpdateJob", "Job", id.ToString(), $"Title: {updateJobDto.Title}");
        
        var result = await jobsService.UpdateJob(id, updateJobDto);
        return HandleResult(result);
    }

    private async Task<IResult> DeleteJob(
        [FromServices] IJobs jobsService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "DeleteJob", "Job", id.ToString());
        
        var result = await jobsService.DeleteJob(id);
        return HandleResult(result);
    }

    private async Task<IResult> GetJobs(
        [FromServices] IJobs jobsService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] int take, 
        int skip, 
        Guid? jobSectionId)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetJobs", "Job", null, $"Take: {take}, Skip: {skip}, JobSectionId: {jobSectionId}");
        
        var result = await jobsService.GetJobs(take, skip, jobSectionId);
        return HandleResult(result);
    }

    private async Task<IResult> GetJobById(
        [FromServices] IJobs jobsService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetJobById", "Job", id.ToString());
        
        var result = await jobsService.GetJobById(id);
        return HandleResult(result);
    }

    private async Task<IResult> JobsSearch(
        [FromServices] IJobs jobsService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? title,
        [FromQuery] string? description,
        [FromQuery] string? requirement,
        [FromQuery] bool? active,
        [FromQuery] Guid? jobSectionId,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include, 
        [FromQuery] int take, 
        [FromQuery] int skip)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "JobsSearch", "Job", null, $"Take: {take}, Skip: {skip}, Title: {title}, JobSectionId: {jobSectionId}");
        
        var search = new JobsSearchDto
        {
            Id = id,
            Title = title,
            Description = description,
            Requirement = requirement,
            Active = active,
            JobSectionId = jobSectionId,
            CreateDate = createDate
        };
        var result = await jobsService.JobSearrch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> JobsSearchCount(
        [FromServices] IJobs jobsService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? title,
        [FromQuery] string? description,
        [FromQuery] string? requirement,
        [FromQuery] bool? active,
        [FromQuery] Guid? jobSectionId,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "JobsSearchCount", "Job", null, $"Title: {title}, JobSectionId: {jobSectionId}");
        
        var search = new JobsSearchDto
        {
            Id = id,
            Title = title,
            Description = description,
            Requirement = requirement,
            Active = active,
            JobSectionId = jobSectionId,
            CreateDate = createDate
        };
        var result = await jobsService.JobSearchCount(search, include);
        return HandleResult(result);
    }
}
