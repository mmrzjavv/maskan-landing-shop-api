using Carter;
using Carter.OpenApi;
using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Features.Categories;
using Landing.Application.Features.Categories.DTOs;
using Landing.Application.Features.Magazine;
using Landing.Domain.Enums;
using Landing.Infrastructure.Identity.TokenHandler;
using Microsoft.AspNetCore.Mvc;
using static Landing.Application.Features.Magazine.DTOs.MagazineDto;

namespace Landing.Api.Endpoint.Modules;

public class MagazineEndpoints : ICarterModule
{
    private string GetCurrentUserId(HttpContext httpContext)
    {
        return httpContext.Items["UserId"]?.ToString() ?? "Anonymous";
    }

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/magazines")
            .WithTags("Magazine")
            .IncludeInOpenApi();

        group.MapGet("/type", MagazineType).AllowAnonymous();
        group.MapGet("/", GetMagazinePreview).AllowAnonymous();
        group.MapGet("/search", MagazineSearch).AllowAnonymous();
        group.MapGet("/search/count", MagazineSearchCount).AllowAnonymous();
        group.MapPost("/category-search", CategorySearch).AllowAnonymous();
        group.MapGet("/{id:guid}", GetMagazineText).AllowAnonymous();
        group.MapGet("/image", GetMagazineImage).AllowAnonymous();
        group.MapPut("/{id:guid}", UpdateMagazine).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapDelete("/{id:guid}", DeleteMagazine).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapPost("/", CreateMagazine).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
        
        
        group.MapGet("/category/search/count", CategorySearchCount).AllowAnonymous();
        group.MapGet("/category/", GetCategories).AllowAnonymous();
        group.MapGet("/category/{id}", GetCategoryById).AllowAnonymous();
        group.MapGet("/category/{id}/exists", CategoryExists).AllowAnonymous();
        group.MapGet("/category/magazine-type/{magazineType}", GetCategoriesByMagazineType).AllowAnonymous();
        group.MapPut("/category/{id}", UpdateCategory).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapDelete("/category/{id}", DeleteCategory).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
        group.MapPost("/category/", CreateCategory).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(),UserRole.SystemAdministrator.ToString()));
    }

    private IResult HandleResult(dynamic result)
    {
        return !result.Success
            ? Results.Json(result, statusCode: (int)result.Status)
            : Results.Ok(result);
    }

    private async Task<IResult> MagazineType(
        [FromServices] IMagazine magazineService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetMagazineTypes", "Magazine");
        var result = await magazineService.GetMagazineTypes();
        return Results.Ok(result);
    }

    private async Task<IResult> GetMagazinePreview(
        [FromServices] IMagazine magazineService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] int take,
        int skip,
        int magazineType,
        string? searchParameter)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "GetMagazinePreview", "Magazine", null,
            $"Type: {magazineType}, Take: {take}, Skip: {skip}");
        var result = await magazineService.GetMagazines(take, skip, magazineType, searchParameter);
        return HandleResult(result);
    }

    private async Task<IResult> MagazineSearch(
        [FromServices] IMagazine magazineService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? title,
        [FromQuery] string? text,
        [FromQuery] bool? active,
        [FromQuery] int type,
        [FromQuery] DateTime? createDate,
        [FromQuery] Guid? categoryId,
        [FromQuery] string? include,
        [FromQuery] int take,
        [FromQuery] int skip)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "MagazineSearch", "Magazine", null,
            $"CategoryId: {categoryId}, Take: {take}, Skip: {skip}");
        var search = new MagazineSearchDto
        {
            Id = id,
            Title = title,
            Text = text,
            Active = active,
            Type = type,
            CreateDate = createDate
        };
        var result = await magazineService.MagazineSearch(search, include, categoryId, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> MagazineSearchCount(
        [FromServices] IMagazine magazineService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? title,
        [FromQuery] string? text,
        [FromQuery] bool? active,
        [FromQuery] int type,
        [FromQuery] DateTime? createDate,
        [FromQuery] Guid categoryId,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "MagazineSearchCount", "Magazine", null,
            $"CategoryId: {categoryId}");
        var search = new MagazineSearchDto
        {
            Id = id,
            Title = title,
            Text = text,
            Active = active,
            Type = type,
            CreateDate = createDate
        };
        var result = await magazineService.MagazineSearchCount(search, include, categoryId);
        return HandleResult(result);
    }

    private async Task<IResult> GetMagazineText(
        [FromServices] IMagazine magazineService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromRoute] Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetMagazineText", "Magazine", id.ToString());
        var result = await magazineService.GetMagazineById(id);
        return HandleResult(result);
    }

    private async Task<IResult> GetMagazineImage(
        [FromServices] IMagazine magazineService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid magazineId,
        int take,
        int skip)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "GetMagazineImage", "Magazine", magazineId.ToString(),
            $"Take: {take}, Skip: {skip}");
        var result = await magazineService.GetMagazineImage(magazineId, take, skip);
        return HandleResult(result);
    }

    private async Task<IResult> UpdateMagazine(
        [FromServices] IMagazine magazineService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        Guid id,
        [FromBody] MagazineUpdateDto dto)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "UpdateMagazine", "Magazine", id.ToString());
        var result = await magazineService.UpdateMagazine(id, dto);
        return HandleResult(result);
    }

    private async Task<IResult> DeleteMagazine(
        [FromServices] IMagazine magazineService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "DeleteMagazine", "Magazine", id.ToString());
        var result = await magazineService.DeleteMagazine(id);
        return HandleResult(result);
    }

    private async Task<IResult> CreateMagazine(
        [FromServices] IMagazine magazineService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] MagazineCreateDto magazineCreateDto)
    {
        var claim = httpContextAccessor.HttpContext!.User.Claims.GetClaimData();
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "CreateMagazine", "Magazine", null,
            $"Title: {magazineCreateDto.Title}");
        var result = await magazineService.CreateMagazine(magazineCreateDto, claim.Id);
        return HandleResult(result);
    }

    #region category endpoints
 private async Task<IResult> CategorySearch(
        [FromServices] ICategory categoryService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? title,
        [FromQuery] int? magazineType,
        [FromQuery] string? description,
        [FromQuery] string? include,
        [FromQuery] int take,
        [FromQuery] int skip)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "CategorySearch", "Category", null, $"Take: {take}, Skip: {skip}");

        var search = new CategoryDto.CategorySearchDto
        {
            Title = title,
            MagazineType = magazineType,
            Description = description
        };
        var result = await categoryService.CategorySearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> CategorySearchCount(
        [FromServices] ICategory categoryService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? title,
        [FromQuery] int? magazineType,
        [FromQuery] string? description,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "CategorySearchCount", "Category");

        var search = new CategoryDto.CategorySearchDto
        {
            Title = title,
            MagazineType = magazineType,
            Description = description
        };
        var result = await categoryService.CategorySearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> GetCategories(
        [FromServices] ICategory categoryService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] int take,
        int skip,
        int? magazineType)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetCategories", "Category", null,
            $"Take: {take}, Skip: {skip}, MagazineType: {magazineType}");

        var result = await categoryService.GetCategories(skip, take, magazineType);
        return HandleResult(result);
    }

    private async Task<IResult> GetCategoryById(
        [FromServices] ICategory categoryService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        Guid id,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetCategoryById", "Category", id.ToString());

        var result = await categoryService.GetCategoryById(id, include);
        return HandleResult(result);
    }

    private async Task<IResult> CategoryExists(
        [FromServices] ICategory categoryService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "CategoryExists", "Category", id.ToString());

        var result = await categoryService.CategoryExists(id);
        return HandleResult(result);
    }

    private async Task<IResult> GetCategoriesByMagazineType(
        [FromServices] ICategory categoryService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        int magazineType,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 10)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetCategoriesByMagazineType", "Category", null,
            $"MagazineType: {magazineType}, Take: {take}, Skip: {skip}");

        var result = await categoryService.GetCategoriesByMagazineType(magazineType, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> UpdateCategory(
        [FromServices] ICategory categoryService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] CategoryDto.CategoryCommandDto update,
        Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "UpdateCategory", "Category", id.ToString(),
            $"Title: {update.Title}");

        var result = await categoryService.UpdateCategory(id, update);
        return HandleResult(result);
    }

    private async Task<IResult> DeleteCategory(
        [FromServices] ICategory categoryService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "DeleteCategory", "Category", id.ToString());

        var result = await categoryService.DeleteCategory(id);
        return HandleResult(result);
    }

    private async Task<IResult> CreateCategory(
        [FromServices] ICategory categoryService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] CategoryDto.CategoryCommandDto create)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "CreateCategory", "Category", null, $"Title: {create.Title}");

        var result = await categoryService.CreateCategory(create);
        return HandleResult(result);
    }
    

    #endregion
}