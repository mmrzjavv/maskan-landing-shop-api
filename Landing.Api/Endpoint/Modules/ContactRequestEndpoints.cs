using Carter;
using Carter.OpenApi;
using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Features.Contact;
using Microsoft.AspNetCore.Mvc;
using static Landing.Application.Features.Contact.DTOs.ContactDto;

namespace Landing.Api.Endpoint.Modules;

public class ContactRequestEndpoints : ICarterModule
{
    private string GetCurrentUserId(HttpContext httpContext)
    {
        return httpContext.Items["UserId"]?.ToString() ?? "Anonymous";
    }

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/contact-requests")
            .WithTags("ContactRequest")
            .IncludeInOpenApi();

        group.MapGet("/", GetContactRequests).RequireAuthorization();
        group.MapGet("/{id}", GetContactRequestById).RequireAuthorization();
        group.MapGet("/search", ContactRequestSearch).AllowAnonymous();
        group.MapGet("/search/count", ContactRequestSearchCount).AllowAnonymous();
        group.MapPost("/", CreateContactRequest).AllowAnonymous();
        group.MapPut("/{id}", Check).RequireAuthorization();
    }

    private IResult HandleResult(dynamic result)
    {
        return !result.Success 
            ? Results.Json(result, statusCode: (int)result.Status) 
            : Results.Ok(result);
    }

    private async Task<IResult> GetContactRequests(
        [FromServices] IContact contactService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? searchParameter, 
        int take, 
        int skip)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetContactRequests", "Contact", null, $"Take: {take}, Skip: {skip}, SearchParam: {searchParameter}");
        
        var result = await contactService.GetContactRequest(searchParameter, take, skip);
        return HandleResult(result);
    }

    private async Task<IResult> GetContactRequestById(
        [FromServices] IContact contactService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetContactRequestById", "Contact", id.ToString());
        
        var result = await contactService.GetContactRequestById(id);
        return HandleResult(result);
    }

    private async Task<IResult> ContactRequestSearch(
        [FromServices] IContact contactService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? name,
        [FromQuery] string? lastName,
        [FromQuery] string? mobileNo,
        [FromQuery] string? email,
        [FromQuery] string? description,
        [FromQuery] bool? isCheck,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include, 
        [FromQuery] int take, 
        [FromQuery] int skip)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "ContactRequestSearch", "Contact", null, $"Take: {take}, Skip: {skip}");
        
        var search = new ContactSearchDto
        {
            Id = id,
            Name = name,
            LastName = lastName,
            MobileNo = mobileNo,
            Email = email,
            Description = description,
            IsCheck = isCheck,
            CreateDate = createDate
        };
        var result = await contactService.ContactRequestSearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> ContactRequestSearchCount(
        [FromServices] IContact contactService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? name,
        [FromQuery] string? lastName,
        [FromQuery] string? mobileNo,
        [FromQuery] string? email,
        [FromQuery] string? description,
        [FromQuery] bool? isCheck,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "ContactRequestSearchCount", "Contact");
        
        var search = new ContactSearchDto
        {
            Id = id,
            Name = name,
            LastName = lastName,
            MobileNo = mobileNo,
            Email = email,
            Description = description,
            IsCheck = isCheck,
            CreateDate = createDate
        };
        var result = await contactService.ContactRequestSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> CreateContactRequest(
        [FromServices] IContact contactService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] CreateContactDto create)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "CreateContactRequest", "Contact", null, $"Name: {create.Name}, Mobile: {create.MobileNo}");
        
        var result = await contactService.CreateContactRequest(create);
        return HandleResult(result);
    }

    private async Task<IResult> Check(
        [FromServices] IContact contactService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "CheckContactRequest", "Contact", id.ToString());
        
        var result = await contactService.Checked(id);
        return HandleResult(result);
    }
}
