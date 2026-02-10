namespace Landing.Api.Endpoint.DTOs;

public record RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}