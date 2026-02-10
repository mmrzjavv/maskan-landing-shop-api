namespace Landing.Application.Features.Auth.DTOs;

public static class AuthDto
{
    public class RequestOtpRequestDto
    {
        public string Phone { get; set; } = string.Empty;
    }

    public class VerifyOtpRequestDto
    {
        public string Phone { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }

    public class AuthTokenResultDto
    {
        public string Token { get; set; } = string.Empty;
        public Guid? UserId { get; set; }
        public string? Name { get; set; }
    }
}
