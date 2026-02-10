using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Features.JobRequest;
using Landing.Application.Features.JobRequest.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Landing.Api.Endpoint.Modules;

[ApiController]
[Route("api/v1/job-requests")]
[Produces("application/json")]
public class JobRequestsController(IJobRequest jobRequestService, ILoggingService loggingService)
    : ControllerBase
{
    private string GetCurrentUserId()
    {
        return HttpContext.Items["UserId"]?.ToString() ?? "Anonymous";
    }

    private IActionResult HandleResult(dynamic result)
    {
        if (result == null)
        {
            return NotFound(); 
        }

        return !result.Success
            ? new JsonResult(result) { StatusCode = (int)result.Status }
            : Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = "ManagementPolicy")]
    public async Task<IActionResult> GetJobRequests([FromQuery] int take, [FromQuery] int skip)
    {
        var currentUserId = GetCurrentUserId();
        loggingService.LogDataAccess(currentUserId, "GetJobRequests", "JobRequest");
        var result = await jobRequestService.GetJobRequests(take, skip);
        return HandleResult(result);
    }

    [HttpGet("states")]
    [Authorize(Policy = "ManagementPolicy")]
    public async Task<IActionResult> GetJobRequestStates()
    {
        var currentUserId = GetCurrentUserId();
        loggingService.LogDataAccess(currentUserId, "GetJobRequestStates", "JobRequest");
        var result = await jobRequestService.GetJobRequestState();
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = "ManagementPolicy")]
    public async Task<IActionResult> GetJobRequestById([FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId();
        loggingService.LogDataAccess(currentUserId, "GetJobRequestById", "JobRequest", id.ToString());
        var result = await jobRequestService.GetJobRequestById(id);
        return HandleResult(result);
    }

    [HttpGet("search")]
    [AllowAnonymous]
    public async Task<IActionResult> JobRequestSearch([FromQuery] JobRequestDto.JobRequestSearchDto search,
        [FromQuery] string? include, [FromQuery] int take, [FromQuery] int skip)
    {
        var currentUserId = GetCurrentUserId();
        loggingService.LogUserActivity(currentUserId, "JobRequestSearch", "JobRequest", null,
            $"Take: {take}, Skip: {skip}");
        var result = await jobRequestService.JobRequestSearch(search, include, skip, take);
        return HandleResult(result);
    }

    [HttpGet("search/count")]
    [AllowAnonymous]
    public async Task<IActionResult> JobRequestSearchCount([FromQuery] JobRequestDto.JobRequestSearchDto search,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId();
        loggingService.LogDataAccess(currentUserId, "JobRequestSearchCount", "JobRequest");
        var result = await jobRequestService.JobRequestSearchCount(search, include);
        return HandleResult(result);
    }

    [HttpPut("update-state")]
    [Authorize(Policy = "ManagementPolicy")]
    public async Task<IActionResult> UpdateJobRequestState([FromQuery] Guid jobRequestId, [FromQuery] int state)
    {
        var currentUserId = GetCurrentUserId();
        loggingService.LogUserActivity(currentUserId, "UpdateJobRequestState", "JobRequest", jobRequestId.ToString(),
            $"NewState: {state}");
        var result = await jobRequestService.UpdateJobRequestState(jobRequestId, state);
        return HandleResult(result);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> CreateJobRequest([FromForm] JobRequestDto.CreateJobRequestDto create)
    {
        var currentUserId = GetCurrentUserId();
        loggingService.LogUserActivity(currentUserId, "CreateJobRequest", "JobRequest", null,
            $"Position: {create.JobId}");
        var result = await jobRequestService.CreateJobRequest(create);
        return HandleResult(result);
    }
}