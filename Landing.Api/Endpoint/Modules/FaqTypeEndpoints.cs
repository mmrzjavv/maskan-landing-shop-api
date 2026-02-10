using Carter;
using Carter.OpenApi;
using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Features.FaqType;
using Landing.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using static Landing.Application.Features.FaqType.DTOs.FaqTypeDto;

namespace Landing.Api.Endpoint.Modules;

public class FaqTypeEndpoints : ICarterModule
{
    private string GetCurrentUserId(HttpContext httpContext)
    {
        return httpContext.Items["UserId"]?.ToString() ?? "Anonymous";
    }

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/faq-types")
            .WithTags("FaqType")
            .IncludeInOpenApi();

        group.MapGet("/", GetFaqTypes).AllowAnonymous();
        group.MapGet("/search", FaqTypeSearch).AllowAnonymous();
        group.MapGet("/search/count", FaqTypeSearchCount).AllowAnonymous();
        group.MapGet("/{id}", GetFaqTypeById).AllowAnonymous();
        group.MapPut("/{id}", UpdateFaqType).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapDelete("/{id}", DeleteFaqType).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapPost("/", CreateFaqType).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
    }

    private IResult HandleResult(dynamic result)
    {
        return !result.Success 
            ? Results.Json(result, statusCode: (int)result.Status) 
            : Results.Ok(result);
    }

    private async Task<IResult> GetFaqTypes(
        [FromServices] IFaqType faqTypeService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? faqTypeId, 
        int take, 
        int skip)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetFaqTypes", "FaqType", null, $"Take: {take}, Skip: {skip}, FaqTypeId: {faqTypeId}");
        
        var result = await faqTypeService.GetFaqTypes(faqTypeId, take, skip);
        return HandleResult(result);
    }

    private async Task<IResult> FaqTypeSearch(
        [FromServices] IFaqType faqTypeService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? displayName,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include, 
        [FromQuery] int take, 
        [FromQuery] int skip)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "FaqTypeSearch", "FaqType", null, $"Take: {take}, Skip: {skip}");
        
        var search = new FaqTypeSearchDto
        {
            Id = id,
            DisplayName = displayName,
            CreateDate = createDate
        };
        var result = await faqTypeService.FaqTypeSearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> FaqTypeSearchCount(
        [FromServices] IFaqType faqTypeService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? displayName,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "FaqTypeSearchCount", "FaqType");
        
        var search = new FaqTypeSearchDto
        {
            Id = id,
            DisplayName = displayName,
            CreateDate = createDate
        };
        var result = await faqTypeService.FaqTypeSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> GetFaqTypeById(
        [FromServices] IFaqType faqTypeService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetFaqTypeById", "FaqType", id.ToString());
        
        var result = await faqTypeService.GetFaqTypeById(id);
        return HandleResult(result);
    }

    private async Task<IResult> UpdateFaqType(
        [FromServices] IFaqType faqTypeService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        Guid id, 
        FaqTypeUpdateReq faqType)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "UpdateFaqType", "FaqType", id.ToString(), $"DisplayName: {faqType.DisplayName}");
        
        var result = await faqTypeService.UpdateFaqType(id, faqType);
        return HandleResult(result);
    }

    private async Task<IResult> DeleteFaqType(
        [FromServices] IFaqType faqTypeService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "DeleteFaqType", "FaqType", id.ToString());
        
        var result = await faqTypeService.DeleteFaqTypes(id);
        return HandleResult(result);
    }

    private async Task<IResult> CreateFaqType(
        [FromServices] IFaqType faqTypeService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        FaqTypeCreateReq faqType)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "CreateFaqType", "FaqType", null, $"DisplayName: {faqType.DisplayName}");
        
        var result = await faqTypeService.CreateFaqType(faqType);
        return HandleResult(result);
    }
}
