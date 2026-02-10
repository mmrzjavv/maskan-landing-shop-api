using System.Security.Claims;

namespace Landing.Api.Endpoint.Middlewares;
public class UserContextMiddleware
{
    private readonly RequestDelegate _next;
    public UserContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        var userId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Anonymous";
        var userIp = context.Connection?.RemoteIpAddress?.ToString() ?? "Unknown";
        var requestPath = context.Request?.Path.Value ?? "Unknown";
        context.Items["UserId"] = userId;
        context.Items["UserIp"] = userIp;
        context.Items["RequestPath"] = requestPath;
        await _next(context);
    }
}