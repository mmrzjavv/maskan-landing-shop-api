using Carter;
using Landing.Application.Features.Auth;
using Microsoft.AspNetCore.Mvc;
using AuthDto = Landing.Application.Features.Auth.DTOs.AuthDto;

namespace Landing.Api.Endpoint.Modules;

public class AuthEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("/api/v1/auth").WithTags("Auth").AllowAnonymous();

        auth.MapPost("request-otp", async ([FromServices] IAuthOtp svc, [FromBody] AuthDto.RequestOtpRequestDto body, CancellationToken ct) =>
        {
            var r = await svc.RequestOtpAsync(body, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        auth.MapPost("verify-otp", async ([FromServices] IAuthOtp svc, [FromBody] AuthDto.VerifyOtpRequestDto body, CancellationToken ct) =>
        {
            var r = await svc.VerifyOtpAsync(body, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
    }
}
