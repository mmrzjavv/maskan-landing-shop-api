using Carter;
using Carter.OpenApi;
using Landing.Api.Endpoint.DTOs;
using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Features.Users;
using Landing.Domain.Enums;
using Landing.Infrastructure.Identity.TokenHandler;
using Microsoft.AspNetCore.Mvc;
using static Landing.Application.Features.Users.DTOs.UserDto;

namespace Landing.Api.Endpoint.Modules;

public class UserEndpoints : ICarterModule
{
    private string GetCurrentUserId(HttpContext httpContext)
    {
        return httpContext.Items["UserId"]?.ToString() ?? "Anonymous";
    }

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/users")
            .WithTags("Users")
            .IncludeInOpenApi();

        group.MapGet("/", GetUsers)
            .RequireAuthorization(policy => policy.RequireRole(UserRole.SystemAdministrator.ToString()));
        group.MapGet("/search", Search)
            .RequireAuthorization(policy => policy.RequireRole(UserRole.SystemAdministrator.ToString()));
        group.MapGet("/search/count", SearchCount)
            .RequireAuthorization(policy => policy.RequireRole(UserRole.SystemAdministrator.ToString()));
        group.MapGet("/{id:guid}", GetById)
            .RequireAuthorization(policy => policy.RequireRole(UserRole.SystemAdministrator.ToString()));
        group.MapPut("/{id:guid}", Update)
            .RequireAuthorization(policy => policy.RequireRole(UserRole.SystemAdministrator.ToString()));
        group.MapDelete("/{id:guid}", Delete)
            .RequireAuthorization(policy => policy.RequireRole(UserRole.SystemAdministrator.ToString()));
        group.MapPost("/", Create)
            .RequireAuthorization(policy => policy.RequireRole(UserRole.SystemAdministrator.ToString()));

        group.MapPost("/login", Login).AllowAnonymous();
        group.MapPost("/refresh-token", RefreshToken).AllowAnonymous();

        group.MapPost("/change-password", ChangePassword).RequireAuthorization();
        group.MapPost("/revoke", RevokeUser).RequireAuthorization();
        group.MapGet("/profile/{userId:guid}", GetProfile).RequireAuthorization();
    }

    private IResult HandleResult(dynamic result)
    {
        return !result.Success
            ? Results.Json(result, statusCode: (int)result.Status)
            : Results.Ok(result);
    }

    private IResult HandleResultWithoutObject(dynamic result)
    {
        return !result.Success ? Results.StatusCode((int)result.Status) : Results.Ok();
    }

    private async Task<IResult> GetUsers(
        [FromServices] IUser userService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        Guid? roleId, Guid? userId, int take, int skip)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetUsers", "User");
        var result = await userService.GetUsersAsync(roleId, userId, take, skip);
        return HandleResult(result);
    }

    private async Task<IResult> Search(
        [FromServices] IUser userService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? searchTerm,
        [FromQuery] UserRole? role,
        [FromQuery] bool? active,
        [FromQuery] string? include,
        [FromQuery] int take = 10,
        [FromQuery] int skip = 0)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "SearchUsers", "User");

        var searchDto = new UserSearchDto
        {
            SearchTerm = searchTerm,
            Role = role,
            Active = active
        };

        var result = await userService.SearchAsync(searchDto, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> SearchCount(
        [FromServices] IUser userService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? searchTerm,
        [FromQuery] UserRole? role,
        [FromQuery] bool? active,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "SearchUserCount", "User");

        var searchDto = new UserSearchDto
        {
            SearchTerm = searchTerm,
            Role = role,
            Active = active
        };

        var result = await userService.SearchCountAsync(searchDto, include);
        return HandleResult(result);
    }

    private async Task<IResult> GetById(
        [FromServices] IUser userService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetUserById", "User", id.ToString());
        var result = await userService.GetByIdAsync(id);
        return HandleResult(result);
    }

    private async Task<IResult> Update(
        [FromServices] IUser userService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        Guid id, [FromBody] UserUpdateReq updateDto)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "Update", "User", id.ToString());
        var result = await userService.UpdateAsync(id, updateDto);
        return HandleResult(result);
    }

    private async Task<IResult> Delete(
        [FromServices] IUser userService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        Guid id)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "Delete", "User", id.ToString());
        var result = await userService.DeleteAsync(id);
        return HandleResult(result);
    }

    private async Task<IResult> Create(
        [FromServices] IUser userService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] UserCreateReq createDto)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "Create", "User", null, $"Username: {createDto.Username}");
        var result = await userService.CreateAsync(createDto);
        return HandleResult(result);
    }

    private async Task<IResult> Login(
        [FromServices] IUser userService,
        [FromServices] TokenHelper tokenHelper,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] UserLoginReq loginRequest)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "LoginAttempt", "User", null,
            $"Username: {loginRequest.Username}");
        var result = await userService.LoginAsync(loginRequest);
        if (!result.Success)
        {
            return HandleResult(result);
        }

        var loginResponse = result.Object!;
        var generatedTokens = tokenHelper.GenerateTokens(loginResponse.Id.ToString(), loginResponse.Username,
            loginResponse.Role.ToString());
        await userService.UpdateRefreshTokenAsync(loginResponse.Id, generatedTokens.RefreshToken,
            generatedTokens.RefreshTokenExpiration);

        var response = new
        {
            result.Message,
            result.Status,
            result.Success,
            User = result.Object,
            generatedTokens.AccessToken,
            generatedTokens.AccessTokenExpiration,
            RefreshToken = generatedTokens.RefreshToken,
            generatedTokens.RefreshTokenExpiration
        };
        return Results.Ok(response);
    }

    private async Task<IResult> ChangePassword(
        [FromServices] IUser userService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] ChangePasswordDto changePasswordRequest)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "ChangePassword", "User",
            changePasswordRequest.UserId.ToString());
        var result = await userService.ChangePasswordAsync(changePasswordRequest);
        return HandleResult(result);
    }

    private async Task<IResult> RefreshToken(
        [FromServices] IUser userService,
        [FromServices] TokenHelper tokenHelper,
        [FromBody] RefreshTokenRequest refreshTokenRequest)
    {
        var result = await userService.GetUserByRefreshTokenAsync(refreshTokenRequest.RefreshToken);
        if (!result.Success)
        {
            return HandleResult(result);
        }

        var user = result.Object!;
        var generatedTokens = tokenHelper.GenerateTokens(user.Id.ToString(), user.Username, user.Role.ToString());
        await userService.UpdateRefreshTokenAsync(user.Id, generatedTokens.RefreshToken,
            generatedTokens.RefreshTokenExpiration);

        var response = new
        {
            generatedTokens.AccessToken,
            generatedTokens.AccessTokenExpiration,
            generatedTokens.RefreshToken,
            generatedTokens.RefreshTokenExpiration,
            result.Message,
            result.Status,
            result.Success
        };
        return Results.Ok(response);
    }

    private async Task<IResult> RevokeUser(
        [FromServices] IUser userService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] RevokeUserRequest revokeUserRequest)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "Logout", "User", revokeUserRequest.UserId.ToString());
        var result = await userService.RevokeUserAsync(revokeUserRequest.UserId);
        return HandleResultWithoutObject(result);
    }

    private async Task<IResult> GetProfile(
        [FromServices] IUser userService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        Guid userId)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogDataAccess(currentUserId, "GetUserProfile", "User", userId.ToString());
        var result = await userService.GetProfileAsync(userId);
        return HandleResult(result);
    }
}