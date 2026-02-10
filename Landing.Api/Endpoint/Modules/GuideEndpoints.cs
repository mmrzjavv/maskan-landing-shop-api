using Carter;
using Carter.OpenApi;
using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Features.Guide;
using Landing.Application.Features.Guide.DTOs;
using Landing.Domain.Enums;
using Landing.Infrastructure.Identity.TokenHandler;
using Microsoft.AspNetCore.Mvc;

namespace Landing.Api.Endpoint.Modules;

public class GuideEndpoints : ICarterModule
{
    private string GetCurrentUserId(HttpContext httpContext)
    {
        return httpContext.Items["UserId"]?.ToString() ?? "Anonymous";
    }

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/guide")
            .WithTags("Guide")
            .IncludeInOpenApi();

        group.MapGet("/", GetGuides).AllowAnonymous();
        group.MapGet("/search", GuideSearch).AllowAnonymous();
        group.MapGet("/search/count", GuideSearchCount).AllowAnonymous();
        group.MapGet("/{id}", GetGuideById).AllowAnonymous();
        group.MapPost("/", CreateGuide).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapPut("/{id}", UpdateGuide).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapDelete("/{id}", DeleteGuide).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
    }

    private IResult HandleResult(dynamic result)
    {
        return !result.Success 
            ? Results.Json(result, statusCode: (int)result.Status) 
            : Results.Ok(result);
    }

    private async Task<IResult> GetGuides(
        [FromServices] IGuide guideService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] int skip, 
        int take)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetGuides", "Guide", null, $"Take: {take}, Skip: {skip}");
        
        var result = await guideService.GetGuides(skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> GuideSearch(
        [FromServices] IGuide guideService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? title,
        [FromQuery] string? include, 
        [FromQuery] int take, 
        [FromQuery] int skip)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GuideSearch", "Guide", null, $"Take: {take}, Skip: {skip}, Title: {title}");
        
        var search = new GuideDto.GuideSearchDto
        {
            Title = title
        };
        var result = await guideService.GuideSearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> GuideSearchCount(
        [FromServices] IGuide guideService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? title,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GuideSearchCount", "Guide", null, $"Title: {title}");
        
        var search = new GuideDto.GuideSearchDto
        {
            Title = title
        };
        var result = await guideService.GuideSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> GetGuideById(
        [FromServices] IGuide guideService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetGuideById", "Guide", id.ToString());
        
        var result = await guideService.GetGuideById(id);
        return HandleResult(result);
    }

    private async Task<IResult> CreateGuide(
        [FromServices] IGuide guideService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] GuideDto.GuideCommandDto request)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        var claim = httpContextAccessor.HttpContext!.User.Claims.GetClaimData();
        loggingService.LogUserActivity(currentUserId, "CreateGuide", "Guide", null, $"Title: {request.Title}");
        
        var result = await guideService.CreateGuide(request, claim.Id);
        return HandleResult(result);
    }

    private async Task<IResult> UpdateGuide(
        [FromServices] IGuide guideService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] GuideDto.GuideCommandDto request, 
        [FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "UpdateGuide", "Guide", id.ToString(), $"Title: {request.Title}");
        
        var result = await guideService.UpdateGuide(id, request);
        return HandleResult(result);
    }

    private async Task<IResult> DeleteGuide(
        [FromServices] IGuide guideService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "DeleteGuide", "Guide", id.ToString());
        
        var result = await guideService.DeleteGuide(id);
        return HandleResult(result);
    }
}
