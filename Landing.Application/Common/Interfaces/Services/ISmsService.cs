namespace Landing.Application.Common.Interfaces.Services;

/// <summary>
/// Abstraction for sending SMS. Use for OTP and bulk SMS.
/// </summary>
public interface ISmsService
{
    /// <summary>
    /// Sends an SMS to the given phone number.
    /// </summary>
    /// <param name="phoneNumber">Recipient phone number (e.g. 09xxxxxxxxx or +98...).</param>
    /// <param name="message">Message body.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if send was accepted (provider may still fail later).</returns>
    Task<bool> SendAsync(string phoneNumber, string message, CancellationToken cancellationToken = default);
}
