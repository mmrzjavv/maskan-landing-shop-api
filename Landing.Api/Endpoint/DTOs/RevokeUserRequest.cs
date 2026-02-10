namespace Landing.Api.Endpoint.DTOs;

public record RevokeUserRequest
{
    public Guid UserId { get; set; }
}