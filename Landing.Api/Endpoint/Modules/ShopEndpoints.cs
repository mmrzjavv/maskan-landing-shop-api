using Carter;
using Landing.Application.Features.Shop.Campaign;
using Landing.Application.Features.Shop.Category;
using Landing.Application.Features.Shop.Checkout;
using Landing.Application.Features.Shop.Invoice;
using Landing.Application.Features.Shop.Order;
using Landing.Application.Features.Shop.Payment;
using Landing.Application.Features.Shop.PaymentMethod;
using Landing.Application.Features.Shop.Product;
using Microsoft.AspNetCore.Mvc;

namespace Landing.Api.Endpoint.Modules;

public class ShopEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var shop = app.MapGroup("/api/v1/shop").WithTags("Shop").AllowAnonymous();

        shop.MapGet("products", async ([FromServices] IProduct svc, [FromQuery] Guid? categoryId, CancellationToken ct) =>
        {
            var r = await svc.GetStorefrontListAsync(categoryId, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        shop.MapGet("products/{id:guid}", async ([FromServices] IProduct svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.GetByIdAsync(id, true, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        shop.MapGet("categories", async ([FromServices] IShopCategory svc, [FromQuery] bool activeOnly, CancellationToken ct) =>
        {
            var r = await svc.GetFlatAsync(activeOnly, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });

        shop.MapPost("cart/validate", async ([FromServices] ICheckout svc, [FromBody] Landing.Application.Features.Shop.Checkout.DTOs.CheckoutDto.CartValidateRequestDto body, [FromQuery] string? discountCode, CancellationToken ct) =>
        {
            var r = await svc.ValidateCartAsync(body, discountCode, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        shop.MapPost("checkout", async ([FromServices] ICheckout svc, [FromBody] Landing.Application.Features.Shop.Checkout.DTOs.CheckoutDto.CheckoutRequestDto body, CancellationToken ct) =>
        {
            var r = await svc.CheckoutAsync(body, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });

        shop.MapGet("orders", async ([FromServices] IOrder svc, [FromQuery] int take, [FromQuery] int skip, [FromQuery] Guid? userId, CancellationToken ct) =>
        {
            var r = await svc.GetPagedAsync(take, skip, null, null, null, userId, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        }).RequireAuthorization();
        shop.MapGet("orders/{id:guid}", async ([FromServices] IOrder svc, Guid id, [FromQuery] Guid? userId, CancellationToken ct) =>
        {
            var r = await svc.GetByIdAsync(id, false, userId, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        }).RequireAuthorization();
        shop.MapGet("orders/{id:guid}/invoice", async ([FromServices] IInvoice svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.GetInvoiceHtmlAsync(id, false, ct);
            if (!r.Success) return Results.Json(r, statusCode: (int)r.Status);
            return Results.Content(r.Object ?? "", "text/html");
        }).RequireAuthorization();

        shop.MapGet("payment-methods", async ([FromServices] IPaymentMethod svc, CancellationToken ct) =>
        {
            var r = await svc.GetActiveForStorefrontAsync(ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        shop.MapPost("payments/init", async ([FromServices] IPayment svc, [FromQuery] Guid orderId, CancellationToken ct) =>
        {
            var r = await svc.InitPaymentAsync(orderId, ct);
            if (!r.Success) return Results.Json(r, statusCode: (int)r.Status);
            return Results.Redirect(r.Object ?? "/");
        });
        shop.MapGet("payments/callback", async ([FromServices] IPayment svc, [FromQuery] Guid orderId, [FromQuery] string? refId, [FromQuery] bool success, CancellationToken ct) =>
        {
            var r = await svc.CallbackAsync(orderId, refId, success, ct);
            return r.Success ? Results.Redirect("/order-success") : Results.Redirect("/order-failed");
        });

        shop.MapGet("campaigns/active", async ([FromServices] ICampaign svc, CancellationToken ct) =>
        {
            var r = await svc.GetActiveForStorefrontAsync(ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        shop.MapGet("campaigns/{id:guid}/products", async ([FromServices] ICampaign svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.GetCampaignProductsAsync(id, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
    }
}
