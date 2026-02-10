using System.Net;
using Landing.Application.Common.Models;
using Landing.Application.Features.Shop.Payment;
using Landing.Domain.Enums;
using Landing.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Landing.Infrastructure.Features.Shop.Payment;

public class PaymentManager : IPayment
{
    private readonly LandingContext _context;

    public PaymentManager(LandingContext context)
    {
        _context = context;
    }

    public async Task<OperationResult<string>> InitPaymentAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<string>("InitPayment");
        try
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
            if (order == null) return op.Failed("Order not found", HttpStatusCode.NotFound);
            if (order.Status != OrderStatus.PendingPayment)
                return op.Failed("Order is not pending payment", HttpStatusCode.BadRequest);
            var payment = new Domain.Entities.Shop.Payment
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                Amount = order.FinalTotal,
                Gateway = "ZarinPal",
                Status = PaymentStatus.Pending,
                CreateDate = DateTime.UtcNow
            };
            await _context.Payments.AddAsync(payment, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            var gatewayUrl = $"https://gateway.example.com/pay?ref={payment.Id}";
            return op.Succeed("OK", HttpStatusCode.OK, gatewayUrl);
        }
        catch (Exception ex)
        {
            return op.Failed("Error initiating payment", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> CallbackAsync(Guid orderId, string? gatewayRef, bool success, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<object>("PaymentCallback");
        try
        {
            var payment = await _context.Payments.FirstOrDefaultAsync(p => p.OrderId == orderId, cancellationToken);
            if (payment == null) return op.Failed("Payment not found", HttpStatusCode.NotFound);
            payment.GatewayRef = gatewayRef;
            payment.Status = success ? PaymentStatus.Success : PaymentStatus.Failed;
            payment.ModifyDate = DateTime.UtcNow;
            var order = await _context.Orders.FindAsync([orderId], cancellationToken);
            if (order != null)
            {
                order.Status = success ? OrderStatus.Paid : OrderStatus.PendingPayment;
                order.ModifyDate = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync(cancellationToken);
            return op.Succeed("OK");
        }
        catch (Exception ex)
        {
            return op.Failed("Error processing callback", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
}
