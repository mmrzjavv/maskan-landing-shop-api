using System.Net;
using System.Text;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace Landing.Api.Endpoint.Middlewares;

public class SwaggerProtectionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public SwaggerProtectionMiddleware(
        RequestDelegate next,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        _next = next;
        _configuration = configuration;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower() ?? string.Empty;

        // Only check Swagger-related paths
        if (!path.StartsWith("/swagger") && 
            !path.StartsWith("/docs") && 
            !path.StartsWith("/scalar") &&
            !path.StartsWith("/openapi"))
        {
            await _next(context);
            return;
        }

        // Check if authentication is enabled via configuration
        var enableAuth = _configuration.GetValue<bool>("Swagger:EnableAuthentication", false);
        
        Log.Information("Swagger protection check - Path: {Path}, EnableAuth: {EnableAuth}", path, enableAuth);
        
        if (!enableAuth)
        {
            // Authentication is disabled, allow access
            Log.Information("Swagger authentication is disabled, allowing access to {Path}", path);
            await _next(context);
            return;
        }

        // Authentication is enabled, check credentials
        var username = _configuration["Swagger:Username"];
        var password = _configuration["Swagger:Password"];

        // If credentials are not configured, log warning and allow access (for safety)
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            Log.Warning("Swagger protection is enabled but credentials are not configured. Swagger will be accessible without authentication.");
            await _next(context);
            return;
        }

        // Log warning if password is still the default, but still require authentication
        if (password == "change-me-in-production")
        {
            Log.Warning("Swagger password is still set to default value 'change-me-in-production'. Please change it! Authentication is still required.");
        }

        // Check for Authorization header
        if (!context.Request.Headers.ContainsKey("Authorization"))
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Swagger UI\"";
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        var authHeader = context.Request.Headers["Authorization"].ToString();
        if (!authHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Swagger UI\"";
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        // Decode the credentials
        var encodedCredentials = authHeader.Substring("Basic ".Length).Trim();
        string decodedCredentials;
        try
        {
            decodedCredentials = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));
        }
        catch
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Swagger UI\"";
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        var credentials = decodedCredentials.Split(':', 2);
        if (credentials.Length != 2)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Swagger UI\"";
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        var providedUsername = credentials[0];
        var providedPassword = credentials[1];

        // Validate credentials
        if (providedUsername != username || providedPassword != password)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Swagger UI\"";
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        await _next(context);
    }
}

