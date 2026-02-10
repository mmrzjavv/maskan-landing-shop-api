using Landing.Application.Common.Models;

namespace Landing.Application.Features.Shop.Payment;

public interface IPayment
{
    Task<OperationResult<string>> InitPaymentAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<OperationResult<object>> CallbackAsync(Guid orderId, string? gatewayRef, bool success, CancellationToken cancellationToken = default);
}
