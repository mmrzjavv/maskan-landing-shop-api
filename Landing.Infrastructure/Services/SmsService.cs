using Landing.Application.Common.Interfaces.Services;
using Serilog;

namespace Landing.Infrastructure.Services;

/// <summary>
/// SMS sending service. Replace the Send implementation with your provider (e.g. Kavenegar, Twilio).
/// </summary>
public class SmsService : ISmsService
{
    public async Task<bool> SendAsync(string phoneNumber, string message, CancellationToken cancellationToken = default)
    {
        try
        {
            // TODO: Add your SMS provider implementation here (e.g. Kavenegar, Twilio).
            // Example: call provider API, then return true if accepted.
            await Task.CompletedTask;
            Log.Information("SMS (mock): To={Phone}, Message={Message}", phoneNumber, message);
            return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "SMS send failed for {Phone}", phoneNumber);
            return false;
        }
    }
}
