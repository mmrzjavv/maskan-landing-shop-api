namespace Landing.Application.Common.Interfaces.Services;

/// <summary>
/// Abstraction for sending email. Use for order confirmation, invoices, notifications.
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Sends an email to the given address.
    /// </summary>
    /// <param name="to">Recipient email address.</param>
    /// <param name="subject">Subject line.</param>
    /// <param name="body">HTML or plain text body.</param>
    /// <param name="isHtml">Whether body is HTML.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if send was accepted.</returns>
    Task<bool> SendAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default);
}
