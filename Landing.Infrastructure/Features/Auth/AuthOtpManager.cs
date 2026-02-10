using System.Net;
using System.Security.Cryptography;
using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Common.Models;
using Landing.Application.Features.Auth;
using static Landing.Application.Features.Auth.DTOs.AuthDto;
using Landing.Domain.Entities.Accounting.Users;
using Landing.Domain.Entities.Shop;
using Landing.Domain.Enums;
using Landing.Application.Features.Users.DTOs;
using Landing.Infrastructure.Data.Context;
using Landing.Infrastructure.Identity.TokenHandler;
using Microsoft.EntityFrameworkCore;

namespace Landing.Infrastructure.Features.Auth;

public class AuthOtpManager : IAuthOtp
{
    private readonly LandingContext _context;
    private readonly ISmsService _smsService;
    private readonly TokenHelper _tokenHelper;
    private const int OtpExpiryMinutes = 5;
    private const int MaxAttempts = 5;
    private const int OtpLength = 5;

    public AuthOtpManager(LandingContext context, ISmsService smsService, TokenHelper tokenHelper)
    {
        _context = context;
        _smsService = smsService;
        _tokenHelper = tokenHelper;
    }

    public async Task<OperationResult<object>> RequestOtpAsync(RequestOtpRequestDto request, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<object>("RequestOtp");
        try
        {
            var phone = NormalizePhone(request.Phone);
            if (string.IsNullOrEmpty(phone))
                return op.Failed("Invalid phone number", HttpStatusCode.BadRequest);

            var existing = await _context.OtpRecords.Where(o => o.Phone == phone).OrderByDescending(o => o.CreatedAt).FirstOrDefaultAsync(cancellationToken);
            if (existing != null && existing.Attempts >= MaxAttempts && existing.ExpiresAt > DateTime.UtcNow)
                return op.Failed("Too many attempts. Try again later.", HttpStatusCode.TooManyRequests);

            var code = GenerateOtp();
            var record = new OtpRecord
            {
                Id = Guid.NewGuid(),
                Phone = phone,
                Code = code,
                ExpiresAt = DateTime.UtcNow.AddMinutes(OtpExpiryMinutes),
                Attempts = 0,
                CreatedAt = DateTime.UtcNow
            };
            await _context.OtpRecords.AddAsync(record, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            // Send OTP via SMS (SMS service has TODO for provider implementation)
            await _smsService.SendAsync(phone, $"Your verification code is: {code}", cancellationToken);

            return op.Succeed("OTP sent");
        }
        catch (Exception ex)
        {
            return op.Failed("Failed to send OTP", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<AuthTokenResultDto>> VerifyOtpAsync(VerifyOtpRequestDto request, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<AuthTokenResultDto>("VerifyOtp");
        try
        {
            var phone = NormalizePhone(request.Phone);
            var record = await _context.OtpRecords.Where(o => o.Phone == phone).OrderByDescending(o => o.CreatedAt).FirstOrDefaultAsync(cancellationToken);
            if (record == null)
                return op.Failed("Invalid or expired code", HttpStatusCode.BadRequest);
            if (record.ExpiresAt < DateTime.UtcNow)
                return op.Failed("Code expired", HttpStatusCode.BadRequest);
            if (record.Attempts >= MaxAttempts)
                return op.Failed("Too many attempts", HttpStatusCode.BadRequest);
            if (record.Code != request.Code)
            {
                record.Attempts++;
                await _context.SaveChangesAsync(cancellationToken);
                return op.Failed("Invalid code", HttpStatusCode.BadRequest);
            }

            var user = await EnsureUserByPhoneAsync(phone, null, cancellationToken);
            if (user == null)
                return op.Failed("Could not create or find user", HttpStatusCode.InternalServerError);

            var loginRes = new UserDto.LoginRes { Id = user.Id, Username = user.Username, Role = user.UserRole, Name = user.Name, LastName = user.LastName, MobileNo = user.MobileNo, Active = user.Active, RoleDisplayName = user.UserRole.ToString(), PasswordNeedUpgrade = false };
            var tokenModel = _tokenHelper.GenerateToken(loginRes);
            return op.Succeed("OK", HttpStatusCode.OK, new AuthTokenResultDto
            {
                Token = tokenModel.Token,
                UserId = user.Id,
                Name = $"{user.Name} {user.LastName}".Trim()
            });
        }
        catch (Exception ex)
        {
            return op.Failed("Verification failed", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<User?> EnsureUserByPhoneAsync(string phone, string? name = null, CancellationToken cancellationToken = default)
    {
        var normalized = NormalizePhone(phone);
        var user = await _context.Users.FirstOrDefaultAsync(u => u.MobileNo == normalized, cancellationToken);
        if (user != null) return user;
        var parts = (name ?? "Guest").Split(' ', 2);
        user = new User
        {
            Id = Guid.NewGuid(),
            Name = parts[0],
            LastName = parts.Length > 1 ? parts[1] : "",
            MobileNo = normalized,
            Username = normalized,
            Password = "",
            Active = true,
            UserRole = UserRole.SupportSpecialist
        };
        await _context.Users.AddAsync(user, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return user;
    }

    private static string NormalizePhone(string phone)
    {
        var p = new string(phone.Where(char.IsDigit).ToArray());
        if (p.StartsWith("98") && p.Length == 12) return "0" + p[2..];
        if (p.Length == 10 && p.StartsWith("9")) return "0" + p;
        return phone;
    }

    private static string GenerateOtp()
    {
        var bytes = new byte[4];
        RandomNumberGenerator.Fill(bytes);
        var n = Math.Abs(BitConverter.ToInt32(bytes, 0)) % (int)Math.Pow(10, OtpLength);
        return n.ToString($"D{OtpLength}");
    }
}
