using Carter;
using Carter.OpenApi;
using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Features.Faq;
using Landing.Domain.Enums;
using Landing.Infrastructure.Identity.TokenHandler;
using Microsoft.AspNetCore.Mvc;
using static Landing.Application.Features.Faq.DTOs.FaqDto;

namespace Landing.Api.Endpoint.Modules;

public class FaqEndpoints : ICarterModule
{
    private string GetCurrentUserId(HttpContext httpContext)
    {
        return httpContext.Items["UserId"]?.ToString() ?? "Anonymous";
    }

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/faq")
            .WithTags("Faq")
            .IncludeInOpenApi();

        group.MapGet("/", GetAllFaqs).AllowAnonymous();
        group.MapGet("/{id:guid}", GetFaqById).AllowAnonymous();
        group.MapGet("/detail-search", SearchFaqs).AllowAnonymous();
        group.MapGet("/faq/{typeId:guid}", GetFaqsByTypeId).AllowAnonymous();
        group.MapGet("/search", FaqSearch).AllowAnonymous();
        group.MapGet("/search/count", FaqSearchCount).AllowAnonymous();
        group.MapPut("/{id:guid}", UpdateFaq).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapDelete("/{id:guid}", DeleteFaq).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapPost("/", CreateFaq).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
    }

    private IResult HandleResult(dynamic result)
    {
        return !result.Success 
            ? Results.Json(result, statusCode: (int)result.Status) 
            : Results.Ok(result);
    }

    private async Task<IResult> GetAllFaqs(
        [FromServices] IFaq faqService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] int take, 
        int skip, 
        Guid? typeId)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetAllFaqs", "Faq", null, $"Take: {take}, Skip: {skip}, TypeId: {typeId}");
        
        var result = await faqService.GetAllFaqs(take, skip, typeId);
        return HandleResult(result);
    }

    private async Task<IResult> GetFaqById(
        [FromServices] IFaq faqService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetFaqById", "Faq", id.ToString());
        
        var result = await faqService.GetFaqById(id);
        return HandleResult(result);
    }

    private async Task<IResult> SearchFaqs(
        [FromServices] IFaq faqService,
        [FromQuery] string searchParameter)
    {
        var result = await faqService.SearchFaqs(searchParameter);
        return HandleResult(result);
    }

    private async Task<IResult> GetFaqsByTypeId(
        [FromServices] IFaq faqService,
        Guid typeId)
    {
        var result = await faqService.GetFaqsByTypeId(typeId);
        return HandleResult(result);
    }

    private async Task<IResult> FaqSearch(
        [FromServices] IFaq faqService,
        [FromQuery] Guid? id,
        [FromQuery] string? faqTitle,
        [FromQuery] string? faqAnswer,
        [FromQuery] bool? active,
        [FromQuery] Guid? faqTypeId,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include, 
        [FromQuery] int take, 
        [FromQuery] int skip)
    {
        var search = new FaqSearchDto
        {
            Id = id,
            FaqTitle = faqTitle,
            FaqAnswer = faqAnswer,
            Active = active,
            FaqTypeId = faqTypeId,
            CreateDate = createDate
        };
        var result = await faqService.FaqSearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> FaqSearchCount(
        [FromServices] IFaq faqService,
        [FromQuery] Guid? id,
        [FromQuery] string? faqTitle,
        [FromQuery] string? faqAnswer,
        [FromQuery] bool? active,
        [FromQuery] Guid? faqTypeId,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include)
    {
        var search = new FaqSearchDto
        {
            Id = id,
            FaqTitle = faqTitle,
            FaqAnswer = faqAnswer,
            Active = active,
            FaqTypeId = faqTypeId,
            CreateDate = createDate
        };
        var result = await faqService.FaqSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> UpdateFaq(
        [FromServices] IFaq faqService,
        Guid id, 
        [FromBody] FaqUpdateDto faqUpdateDto)
    {
        var result = await faqService.UpdateFaq(id, faqUpdateDto);
        return HandleResult(result);
    }

    private async Task<IResult> DeleteFaq(
        [FromServices] IFaq faqService,
        Guid id)
    {
        var result = await faqService.DeleteFaq(id);
        return HandleResult(result);
    }

    private async Task<IResult> CreateFaq(
        [FromServices] IFaq faqService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] FaqCreateDto faqCreateDto)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        var claim = httpContextAccessor.HttpContext!.User.Claims.GetClaimData();
        loggingService.LogUserActivity(currentUserId, "CreateFaq", "Faq", null, $"Title: {faqCreateDto.FaqTitle}, TypeId: {faqCreateDto.FaqTypeId}");
        
        var result = await faqService.CreateFaq(faqCreateDto, claim.Id);
        return HandleResult(result);
    }
}
