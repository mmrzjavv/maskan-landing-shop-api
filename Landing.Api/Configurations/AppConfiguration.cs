using Carter;
using Landing.Api;
using Landing.Api.Configurations.ServiceRegisters;
using Landing.Api.Endpoint.Middlewares;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;

namespace Landing.Api.Configurations;

public static class AppConfiguration
{
    #region Public methods

    public static void ConfigureApplication(this WebApplication app)
    {
        Log.Information("Starting Maskan.landing API application...");

        // Apply pending EF Core migrations on startup (e.g. PostgreSQL)
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<Landing.Infrastructure.Data.Context.LandingContext>();
            db.Database.Migrate();
        }

        app.Lifetime.ApplicationStopped.Register(Log.CloseAndFlush);

        app.UseStaticFiles();

        // Add Swagger protection middleware before Swagger UI (only in production)
        app.UseMiddleware<SwaggerProtectionMiddleware>();

        app.UseSwagger(opt => { opt.RouteTemplate = "openapi/{documentName}.json"; });

        app.UseSwaggerUI(opt =>
        {
            opt.RoutePrefix = "swagger";
            var swaggerJsonBasePath = string.IsNullOrEmpty(opt.RoutePrefix) ? "." : "..";
            opt.SwaggerEndpoint($"{swaggerJsonBasePath}/openapi/v1.json", "Maskan.landing API v1");
            opt.DisplayRequestDuration();
        });

        app.MapScalarApiReference(opt =>
        {
            opt.Title = "Maskan.landing";
            opt.Theme = ScalarTheme.BluePlanet;
            opt.DefaultHttpClient = new(ScalarTarget.Http, ScalarClient.Http11);
        });

        app.UseMiddleware<PaginationValidationMiddleware>();
        app.UseMiddleware<ValidationErrorHandlingMiddleware>();
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        app.UseReDoc(c =>
        {
            c.RoutePrefix = "docs";
            var swaggerJsonBasePath = string.IsNullOrEmpty(c.RoutePrefix) ? "." : "..";
            c.SpecUrl($"{swaggerJsonBasePath}/openapi/v1.json");
            c.DocumentTitle = "Maskan.landing API Documentation";
            c.ExpandResponses("200-299");
        });

        app.UseRouting();
        app.UseMiddleware<UserContextMiddleware>();
        app.UseCors("CorsPolicy");
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        app.MapCarter();

        if (app.Environment.IsProduction())
        {
            Log.Information("App listening on port 80 (Liara production)");
        }

        app.LogApplicationAddresses();
    }

    #endregion
} 