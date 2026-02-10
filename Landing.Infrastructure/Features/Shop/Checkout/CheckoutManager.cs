using System.Net;
using Landing.Application.Common.Models;
using Landing.Application.Features.Shop.Checkout;
using static Landing.Application.Features.Shop.Checkout.DTOs.CheckoutDto;
using Landing.Domain.Entities.Shop;
using Landing.Domain.Enums;
using Landing.Domain.Interfaces.Repositories;
using Landing.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Landing.Infrastructure.Features.Shop.Checkout;

public class CheckoutManager : ICheckout
{
    private readonly LandingContext _context;
    private readonly IUnitOfWork _unitOfWork;

    public CheckoutManager(LandingContext context, IUnitOfWork unitOfWork)
    {
        _context = context;
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult<CartValidateResultDto>> ValidateCartAsync(CartValidateRequestDto request, string? discountCode, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<CartValidateResultDto>("ValidateCart");
        try
        {
            if (request.Items == null || request.Items.Count == 0)
                return op.Failed("Cart is empty", HttpStatusCode.BadRequest);

            var productIds = request.Items.Select(x => x.ProductId).Distinct().ToList();
            var products = await _context.Products.AsNoTracking().Where(p => productIds.Contains(p.Id) && p.IsActive).ToDictionaryAsync(p => p.Id, cancellationToken);

            var items = new List<CartValidateItemResultDto>();
            decimal subTotal = 0;
            foreach (var item in request.Items)
            {
                if (!products.TryGetValue(item.ProductId, out var product))
                {
                    items.Add(new CartValidateItemResultDto { ProductId = item.ProductId, ProductName = "?", RequestedQuantity = item.Quantity, AvailableQuantity = 0, UnitPrice = 0, LineTotal = 0, IsAvailable = false });
                    continue;
                }
                var available = Math.Min(product.Stock, item.Quantity);
                var lineTotal = product.Price * item.Quantity;
                subTotal += lineTotal;
                items.Add(new CartValidateItemResultDto
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    RequestedQuantity = item.Quantity,
                    AvailableQuantity = product.Stock,
                    UnitPrice = product.Price,
                    LineTotal = lineTotal,
                    IsAvailable = product.Stock >= item.Quantity
                });
            }

            decimal discountAmount = 0;
            if (!string.IsNullOrWhiteSpace(discountCode))
            {
                var discount = await _context.DiscountCodes.AsNoTracking()
                    .FirstOrDefaultAsync(d => d.Code == discountCode && d.IsActive && d.StartAt <= DateTime.UtcNow && d.EndAt >= DateTime.UtcNow, cancellationToken);
                if (discount != null)
                {
                    if (discount.MinOrderAmount.HasValue && subTotal < discount.MinOrderAmount.Value)
                        discountAmount = 0;
                    else if (discount.Type == DiscountCodeType.Percent)
                        discountAmount = subTotal * (decimal)discount.Value / 100;
                    else
                        discountAmount = Math.Min((decimal)discount.Value, subTotal);
                }
            }

            var total = Math.Max(0, subTotal - discountAmount);
            return op.Succeed("OK", HttpStatusCode.OK, new CartValidateResultDto
            {
                Items = items,
                SubTotal = subTotal,
                DiscountAmount = discountAmount,
                Total = total,
                AllAvailable = items.All(x => x.IsAvailable)
            });
        }
        catch (Exception ex)
        {
            return op.Failed("Validation failed", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<CheckoutResultDto>> CheckoutAsync(CheckoutRequestDto request, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<CheckoutResultDto>("Checkout");
        try
        {
            if (request.Items == null || request.Items.Count == 0)
                return op.Failed("Cart is empty", HttpStatusCode.BadRequest);

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                decimal subTotal = 0;
                var orderItems = new List<OrderItem>();
                foreach (var item in request.Items)
                {
                    var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == item.ProductId, cancellationToken);
                    if (product == null)
                    {
                        await _unitOfWork.RollbackTransactionAsync();
                        return op.Failed($"Product {item.ProductId} not found", HttpStatusCode.BadRequest);
                    }
                    if (product.Stock < item.Quantity)
                    {
                        await _unitOfWork.RollbackTransactionAsync();
                        return op.Failed($"Product {product.Name} is out of stock (requested {item.Quantity}, available {product.Stock})", HttpStatusCode.BadRequest);
                    }
                    product.Stock -= item.Quantity;
                    subTotal += product.Price * item.Quantity;
                    orderItems.Add(new OrderItem
                    {
                        Id = Guid.NewGuid(),
                        OrderId = Guid.Empty,
                        ProductId = product.Id,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price,
                        ProductNameSnapshot = product.Name,
                        CreateDate = DateTime.UtcNow
                    });
                }

                decimal discountAmount = 0;
                Guid? discountCodeId = null;
                if (!string.IsNullOrWhiteSpace(request.DiscountCode))
                {
                    var discount = await _context.DiscountCodes.FirstOrDefaultAsync(d => d.Code == request.DiscountCode && d.IsActive && d.StartAt <= DateTime.UtcNow && d.EndAt >= DateTime.UtcNow, cancellationToken);
                    if (discount != null)
                    {
                        if (discount.MinOrderAmount.HasValue && subTotal < discount.MinOrderAmount.Value)
                        { }
                        else if (discount.MaxUses.HasValue && discount.UsedCount >= discount.MaxUses.Value)
                        {
                            await _unitOfWork.RollbackTransactionAsync();
                            return op.Failed("Discount code has reached maximum uses", HttpStatusCode.BadRequest);
                        }
                        else
                        {
                            discountCodeId = discount.Id;
                            if (discount.Type == DiscountCodeType.Percent)
                                discountAmount = subTotal * (decimal)discount.Value / 100;
                            else
                                discountAmount = Math.Min((decimal)discount.Value, subTotal);
                        }
                    }
                }

                var finalTotal = Math.Max(0, subTotal - discountAmount);
                var order = new Order
                {
                    Id = Guid.NewGuid(),
                    UserId = request.UserId,
                    GuestEmail = request.GuestEmail,
                    GuestPhone = request.GuestPhone,
                    Status = OrderStatus.PendingPayment,
                    Total = subTotal,
                    DiscountAmount = discountAmount,
                    FinalTotal = finalTotal,
                    ShippingAddressJson = request.ShippingAddressJson,
                    PaymentMethodId = request.PaymentMethodId,
                    DiscountCodeId = discountCodeId,
                    CreateDate = DateTime.UtcNow
                };

                PaymentMethod? paymentMethod = null;
                if (request.PaymentMethodId.HasValue)
                    paymentMethod = await _context.PaymentMethods.FirstOrDefaultAsync(pm => pm.Id == request.PaymentMethodId.Value && pm.IsActive, cancellationToken);

                if (paymentMethod != null && paymentMethod.Type == PaymentMethodType.CardToCard)
                {
                    order.Status = OrderStatus.PendingTransfer;
                    if (discountCodeId.HasValue)
                    {
                        var dc = await _context.DiscountCodes.FindAsync([discountCodeId.Value], cancellationToken);
                        if (dc != null) { dc.UsedCount++; _context.DiscountCodes.Update(dc); }
                    }
                }

                await _context.Orders.AddAsync(order, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                foreach (var oi in orderItems)
                {
                    oi.OrderId = order.Id;
                    oi.CreateDate = DateTime.UtcNow;
                }
                await _context.OrderItems.AddRangeAsync(orderItems, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                string? gatewayUrl = null;
                string? pendingDisplayText = null;
                if (paymentMethod != null)
                {
                    if (paymentMethod.Type == PaymentMethodType.CardToCard)
                        pendingDisplayText = paymentMethod.DisplayText ?? $"Transfer to card: {MaskCard(paymentMethod.CardNumber)}";
                    else if (paymentMethod.Type == PaymentMethodType.OnlineGateway)
                    {
                        var payment = new Landing.Domain.Entities.Shop.Payment
                        {
                            Id = Guid.NewGuid(),
                            OrderId = order.Id,
                            Amount = finalTotal,
                            Gateway = paymentMethod.GatewayName,
                            Status = PaymentStatus.Pending,
                            CreateDate = DateTime.UtcNow
                        };
                        await _context.Payments.AddAsync(payment, cancellationToken);
                        await _context.SaveChangesAsync(cancellationToken);
                        gatewayUrl = $"/api/v1/shop/payments/init?orderId={order.Id}";
                    }
                }

                await _unitOfWork.CommitTransactionAsync();

                return op.Succeed("OK", HttpStatusCode.OK, new CheckoutResultDto
                {
                    OrderId = order.Id,
                    Status = order.Status.ToString(),
                    FinalTotal = finalTotal,
                    PaymentGatewayUrl = gatewayUrl,
                    PendingTransferDisplayText = pendingDisplayText
                });
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            return op.Failed("Checkout failed", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    private static string MaskCard(string? card) => string.IsNullOrEmpty(card) || card.Length < 4 ? "****" : card[^4..].PadLeft(card.Length, '*');
}
