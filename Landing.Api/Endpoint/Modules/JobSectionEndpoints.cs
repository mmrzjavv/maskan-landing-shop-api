using Carter;
using Carter.OpenApi;
using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Features.JobSection;
using Landing.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using static Landing.Application.Features.JobSection.DTOs.JobSectionDto;

namespace Landing.Api.Endpoint.Modules;

public class JobSectionEndpoints : ICarterModule
{
    private string GetCurrentUserId(HttpContext httpContext)
    {
        return httpContext.Items["UserId"]?.ToString() ?? "Anonymous";
    }

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/job-sections")
            .WithTags("JobSection")
            .IncludeInOpenApi();

        group.MapGet("/", GetJobSections).RequireAuthorization();
        group.MapGet("/search", JobSectionSearch).AllowAnonymous();
        group.MapGet("/search/count", JobSectionSearchCount).AllowAnonymous();
        group.MapPut("/{id}", UpdateJobSection).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.HumanResources.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapDelete("/{id:guid}", DeleteJobSection).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.HumanResources.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapPost("/", CreateJobSection).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.HumanResources.ToString(),UserRole.SystemAdministrator.ToString()));
    }

    private IResult HandleResult(dynamic result)
    {
        return !result.Success
            ? Results.Json(result, statusCode: (int)result.Status)
            : Results.Ok(result);
    }

    private async Task<IResult> GetJobSections(
        [FromServices] IJobSection jobSectionService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] int skip,
        [FromQuery] int take
    )
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetJobSections", "JobSection", null, $"Take: {take}, Skip: {skip}");
        
        var result = await jobSectionService.GetJobSections(skip , take);
        return HandleResult(result);
    }

    private async Task<IResult> JobSectionSearch(
        [FromServices] IJobSection jobSectionService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? jobSectionName,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include,
        [FromQuery] int take,
        [FromQuery] int skip)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "JobSectionSearch", "JobSection", null, $"Take: {take}, Skip: {skip}, JobSectionName: {jobSectionName}");
        
        var search = new JobSectionSearchDto
        {
            JobSectionName = jobSectionName,
        };
        var result = await jobSectionService.JobSectionSearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> JobSectionSearchCount(
        [FromServices] IJobSection jobSectionService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? jobSectionName,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "JobSectionSearchCount", "JobSection", null, $"JobSectionName: {jobSectionName}");
        
        var search = new JobSectionSearchDto
        {
            JobSectionName = jobSectionName,
        };
        var result = await jobSectionService.JobSectionSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> UpdateJobSection(
        [FromServices] IJobSection jobSectionService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] JobSectionUpdateDto jobSection,
        Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "UpdateJobSection", "JobSection", id.ToString(), $"JobSectionName: {jobSection.JobSectionName}");
        
        var result = await jobSectionService.UpdateJobSection(id, jobSection);
        return HandleResult(result);
    }

    private async Task<IResult> DeleteJobSection(
        [FromServices] IJobSection jobSectionService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "DeleteJobSection", "JobSection", id.ToString());
        
        var result = await jobSectionService.DeleteJobSection(id);
        return HandleResult(result);
    }

    private async Task<IResult> CreateJobSection(
        [FromServices] IJobSection jobSectionService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] JobSectionCreateDto jobSection)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "CreateJobSection", "JobSection", null, $"JobSectionName: {jobSection.JobSectionName}");
        
        var result = await jobSectionService.CreateJobSection(jobSection);
        return HandleResult(result);
    }
}