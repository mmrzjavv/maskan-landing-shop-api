using Landing.Application.Common.Models;
using static Landing.Application.Features.Shop.Checkout.DTOs.CheckoutDto;

namespace Landing.Application.Features.Shop.Checkout;

public interface ICheckout
{
    Task<OperationResult<CartValidateResultDto>> ValidateCartAsync(CartValidateRequestDto request, string? discountCode, CancellationToken cancellationToken = default);
    Task<OperationResult<CheckoutResultDto>> CheckoutAsync(CheckoutRequestDto request, CancellationToken cancellationToken = default);
}
