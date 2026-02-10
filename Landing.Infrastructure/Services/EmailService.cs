using Landing.Application.Common.Interfaces.Services;
using Serilog;

namespace Landing.Infrastructure.Services;

/// <summary>
/// Email sending service. Replace the Send implementation with your SMTP or provider (e.g. SendGrid, SMTP).
/// </summary>
public class EmailService : IEmailService
{
    public async Task<bool> SendAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default)
    {
        try
        {
            // TODO: Add your email provider implementation here (e.g. SMTP, SendGrid, etc.).
            await Task.CompletedTask;
            Log.Information("Email (mock): To={To}, Subject={Subject}", to, subject);
            return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Email send failed to {To}", to);
            return false;
        }
    }
}
