using Landing.Application.Common.Models;
using static Landing.Application.Features.Auth.DTOs.AuthDto;

namespace Landing.Application.Features.Auth;

public interface IAuthOtp
{
    Task<OperationResult<object>> RequestOtpAsync(RequestOtpRequestDto request, CancellationToken cancellationToken = default);
    Task<OperationResult<AuthTokenResultDto>> VerifyOtpAsync(VerifyOtpRequestDto request, CancellationToken cancellationToken = default);
    Task<Domain.Entities.Accounting.Users.User?> EnsureUserByPhoneAsync(string phone, string? name = null, CancellationToken cancellationToken = default);
}
