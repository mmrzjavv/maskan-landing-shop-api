using Carter;
using Carter.OpenApi;
using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Features.MultiMedia;
using Landing.Application.Features.MultiMedia.DTOs;
using Landing.Domain.Enums;
using Landing.Infrastructure.Identity.TokenHandler;
using Microsoft.AspNetCore.Mvc;

namespace Landing.Api.Endpoint.Modules;

public class MultiMediaEndpoints : ICarterModule
{
    private string GetCurrentUserId(HttpContext httpContext)
    {
        return httpContext.Items["UserId"]?.ToString() ?? "Anonymous";
    }

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/multi-media")
            .WithTags("MultiMedia")
            .IncludeInOpenApi();

        group.MapGet("/", GetMultiMedia).AllowAnonymous();
        group.MapGet("/search", MultiMediaSearch).AllowAnonymous();
        group.MapGet("/search/count", MultiMediaSearchCount).AllowAnonymous();
        group.MapGet("/{id}", GetMultiMediaById).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapPost("/", CreateMultiMedia).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapPut("/{id}", UpdateMultiMedia).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapDelete("/{id}", DeleteMultiMedia).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
    }

    private IResult HandleResult(dynamic result)
    {
        return !result.Success 
            ? Results.Json(result, statusCode: (int)result.Status) 
            : Results.Ok(result);
    }

    private async Task<IResult> GetMultiMedia(
        [FromServices] IMultiMedia multiMediaService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] int skip, 
        int take)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetMultiMedia", "MultiMedia", null, $"Take: {take}, Skip: {skip}");
        
        var result = await multiMediaService.GetMultiMedia(skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> MultiMediaSearch(
        [FromServices] IMultiMedia multiMediaService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? description,
        [FromQuery] string? include, 
        [FromQuery] int take, 
        [FromQuery] int skip)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "MultiMediaSearch", "MultiMedia", null, $"Take: {take}, Skip: {skip}, Description: {description}");
        
        var search = new MultiMediaDto.MultiMediaSearchDto
        {
            Description = description
        };
        var result = await multiMediaService.MultiMediaSearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> MultiMediaSearchCount(
        [FromServices] IMultiMedia multiMediaService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? description,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "MultiMediaSearchCount", "MultiMedia", null, $"Description: {description}");
        
        var search = new MultiMediaDto.MultiMediaSearchDto
        {
            Description = description
        };
        var result = await multiMediaService.MultiMediaSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> GetMultiMediaById(
        [FromServices] IMultiMedia multiMediaService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetMultiMediaById", "MultiMedia", id.ToString());
        
        var result = await multiMediaService.GetMultiMediaById(id);
        return HandleResult(result);
    }

    private async Task<IResult> CreateMultiMedia(
        [FromServices] IMultiMedia multiMediaService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] MultiMediaDto.MultiMediaCommandDto request)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        var claim = httpContextAccessor.HttpContext!.User.Claims.GetClaimData();
        loggingService.LogUserActivity(currentUserId, "CreateMultiMedia", "MultiMedia", null, $"Description: {request.Description}");
        
        var result = await multiMediaService.CreateMultiMedia(request, claim.Id);
        return HandleResult(result);
    }

    private async Task<IResult> UpdateMultiMedia(
        [FromServices] IMultiMedia multiMediaService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] MultiMediaDto.MultiMediaCommandDto request, 
        [FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "UpdateMultiMedia", "MultiMedia", id.ToString(), $"Description: {request.Description}");
        
        var result = await multiMediaService.UpdateMultiMedia(id, request);
        return HandleResult(result);
    }

    private async Task<IResult> DeleteMultiMedia(
        [FromServices] IMultiMedia multiMediaService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "DeleteMultiMedia", "MultiMedia", id.ToString());
        
        var result = await multiMediaService.DeleteMultiMedia(id);
        return HandleResult(result);
    }
}
