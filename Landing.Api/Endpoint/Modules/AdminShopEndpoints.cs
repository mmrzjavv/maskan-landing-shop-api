using Carter;
using Landing.Application.Features.Shop.Campaign;
using Landing.Application.Features.Shop.Category;
using Landing.Application.Features.Shop.DiscountCode;
using Landing.Application.Features.Shop.Invoice;
using Landing.Application.Features.Shop.Order;
using Landing.Application.Features.Shop.PaymentMethod;
using Landing.Application.Features.Shop.Product;
using Landing.Application.Features.Shop.ProductField;
using Landing.Application.Features.Shop.Reports;
using Landing.Application.Features.Shop.SmsBulk;
using Landing.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Landing.Api.Endpoint.Modules;

public class AdminShopEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var admin = app.MapGroup("/api/v1/admin").WithTags("Admin Shop").RequireAuthorization("SystemAdministratorPolicy");

        Products(admin);
        Categories(admin);
        Orders(admin);
        DiscountCodes(admin);
        PaymentMethods(admin);
        ProductFields(admin);
        Campaigns(admin);
        Reports(admin);
        SmsBulk(admin);
    }

    private static void Products(RouteGroupBuilder admin)
    {
        admin.MapPost("products", async ([FromServices] IProduct svc, [FromBody] Landing.Application.Features.Shop.Product.DTOs.ProductDto.CreateProductDto dto, CancellationToken ct) =>
        {
            var r = await svc.CreateAsync(dto, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("products", async ([FromServices] IProduct svc, [FromQuery] int take, [FromQuery] int skip, [FromQuery] string? search, [FromQuery] Guid? categoryId, [FromQuery] bool? isActive, CancellationToken ct) =>
        {
            var r = await svc.GetPagedAsync(take, skip, search, categoryId, isActive ?? true, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("products/{id:guid}", async ([FromServices] IProduct svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.GetByIdAsync(id, false, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapPut("products/{id:guid}", async ([FromServices] IProduct svc, Guid id, [FromBody] Landing.Application.Features.Shop.Product.DTOs.ProductDto.UpdateProductDto dto, CancellationToken ct) =>
        {
            var r = await svc.UpdateAsync(id, dto, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapDelete("products/{id:guid}", async ([FromServices] IProduct svc, Guid id, [FromQuery] bool soft, CancellationToken ct) =>
        {
            var r = await svc.DeleteOrDeactivateAsync(id, soft, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
    }

    private static void Categories(RouteGroupBuilder admin)
    {
        admin.MapPost("categories", async ([FromServices] IShopCategory svc, [FromBody] Landing.Application.Features.Shop.Category.DTOs.CategoryDto.CreateCategoryDto dto, CancellationToken ct) =>
        {
            var r = await svc.CreateAsync(dto, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("categories", async ([FromServices] IShopCategory svc, [FromQuery] bool tree, [FromQuery] bool activeOnly, CancellationToken ct) =>
        {
            var r = tree ? await svc.GetTreeAsync(activeOnly, ct) : await svc.GetFlatAsync(activeOnly, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("categories/{id:guid}", async ([FromServices] IShopCategory svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.GetByIdAsync(id, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapPut("categories/{id:guid}", async ([FromServices] IShopCategory svc, Guid id, [FromBody] Landing.Application.Features.Shop.Category.DTOs.CategoryDto.UpdateCategoryDto dto, CancellationToken ct) =>
        {
            var r = await svc.UpdateAsync(id, dto, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapDelete("categories/{id:guid}", async ([FromServices] IShopCategory svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.DeleteAsync(id, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
    }

    private static void Orders(RouteGroupBuilder admin)
    {
        admin.MapGet("orders", async ([FromServices] IOrder svc, [FromQuery] int take, [FromQuery] int skip, [FromQuery] string? status, [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct) =>
        {
            Landing.Domain.Enums.OrderStatus? s = null;
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<Landing.Domain.Enums.OrderStatus>(status, true, out var v)) s = v;
            var r = await svc.GetPagedAsync(take, skip, s, from, to, null, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("orders/{id:guid}", async ([FromServices] IOrder svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.GetByIdAsync(id, true, null, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapPut("orders/{id:guid}/status", async ([FromServices] IOrder svc, Guid id, [FromBody] Landing.Application.Features.Shop.Order.DTOs.OrderDto.UpdateOrderStatusDto dto, CancellationToken ct) =>
        {
            var r = await svc.UpdateStatusAsync(id, dto.Status, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("orders/{id:guid}/invoice", async ([FromServices] IInvoice svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.GetInvoiceHtmlAsync(id, true, ct);
            if (!r.Success) return Results.Json(r, statusCode: (int)r.Status);
            return Results.Content(r.Object ?? "", "text/html");
        });
    }

    private static void DiscountCodes(RouteGroupBuilder admin)
    {
        admin.MapPost("discount-codes", async ([FromServices] IDiscountCode svc, [FromBody] Landing.Application.Features.Shop.DiscountCode.DTOs.DiscountCodeDto.CreateDiscountCodeDto dto, CancellationToken ct) =>
        {
            var r = await svc.CreateAsync(dto, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("discount-codes", async ([FromServices] IDiscountCode svc, [FromQuery] int take, [FromQuery] int skip, CancellationToken ct) =>
        {
            var r = await svc.GetPagedAsync(take, skip, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("discount-codes/{id:guid}", async ([FromServices] IDiscountCode svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.GetByIdAsync(id, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapPut("discount-codes/{id:guid}", async ([FromServices] IDiscountCode svc, Guid id, [FromBody] Landing.Application.Features.Shop.DiscountCode.DTOs.DiscountCodeDto.UpdateDiscountCodeDto dto, CancellationToken ct) =>
        {
            var r = await svc.UpdateAsync(id, dto, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapDelete("discount-codes/{id:guid}", async ([FromServices] IDiscountCode svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.DeleteAsync(id, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
    }

    private static void PaymentMethods(RouteGroupBuilder admin)
    {
        admin.MapPost("payment-methods", async ([FromServices] IPaymentMethod svc, [FromBody] Landing.Application.Features.Shop.PaymentMethod.DTOs.PaymentMethodDto.CreatePaymentMethodDto dto, CancellationToken ct) =>
        {
            var r = await svc.CreateAsync(dto, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("payment-methods", async ([FromServices] IPaymentMethod svc, [FromQuery] int take, [FromQuery] int skip, CancellationToken ct) =>
        {
            var r = await svc.GetPagedAsync(take, skip, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("payment-methods/{id:guid}", async ([FromServices] IPaymentMethod svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.GetByIdAsync(id, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapPut("payment-methods/{id:guid}", async ([FromServices] IPaymentMethod svc, Guid id, [FromBody] Landing.Application.Features.Shop.PaymentMethod.DTOs.PaymentMethodDto.UpdatePaymentMethodDto dto, CancellationToken ct) =>
        {
            var r = await svc.UpdateAsync(id, dto, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapDelete("payment-methods/{id:guid}", async ([FromServices] IPaymentMethod svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.DeleteAsync(id, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapPut("payment-methods/{id:guid}/toggle", async ([FromServices] IPaymentMethod svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.ToggleActiveAsync(id, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
    }

    private static void ProductFields(RouteGroupBuilder admin)
    {
        admin.MapPost("product-fields", async ([FromServices] IProductField svc, [FromBody] Landing.Application.Features.Shop.ProductField.DTOs.ProductFieldDto.CreateProductFieldDto dto, CancellationToken ct) =>
        {
            var r = await svc.CreateAsync(dto, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("product-fields", async ([FromServices] IProductField svc, [FromQuery] int take, [FromQuery] int skip, CancellationToken ct) =>
        {
            var r = await svc.GetPagedAsync(take, skip, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("product-fields/{id:guid}", async ([FromServices] IProductField svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.GetByIdAsync(id, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapPut("product-fields/{id:guid}", async ([FromServices] IProductField svc, Guid id, [FromBody] Landing.Application.Features.Shop.ProductField.DTOs.ProductFieldDto.UpdateProductFieldDto dto, CancellationToken ct) =>
        {
            var r = await svc.UpdateAsync(id, dto, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapDelete("product-fields/{id:guid}", async ([FromServices] IProductField svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.DeleteAsync(id, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
    }

    private static void Campaigns(RouteGroupBuilder admin)
    {
        admin.MapPost("campaigns", async ([FromServices] ICampaign svc, [FromBody] Landing.Application.Features.Shop.Campaign.DTOs.CampaignDto.CreateCampaignDto dto, CancellationToken ct) =>
        {
            var r = await svc.CreateAsync(dto, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("campaigns", async ([FromServices] ICampaign svc, [FromQuery] int take, [FromQuery] int skip, CancellationToken ct) =>
        {
            var r = await svc.GetPagedAsync(take, skip, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("campaigns/{id:guid}", async ([FromServices] ICampaign svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.GetByIdAsync(id, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapPut("campaigns/{id:guid}", async ([FromServices] ICampaign svc, Guid id, [FromBody] Landing.Application.Features.Shop.Campaign.DTOs.CampaignDto.UpdateCampaignDto dto, CancellationToken ct) =>
        {
            var r = await svc.UpdateAsync(id, dto, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapDelete("campaigns/{id:guid}", async ([FromServices] ICampaign svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.DeleteAsync(id, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapPost("campaigns/{id:guid}/products", async ([FromServices] ICampaign svc, Guid id, [FromBody] List<Guid> productIds, CancellationToken ct) =>
        {
            var r = await svc.SetProductsAsync(id, productIds ?? [], ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapDelete("campaigns/{id:guid}/products/{productId:guid}", async ([FromServices] ICampaign svc, Guid id, Guid productId, CancellationToken ct) =>
        {
            var r = await svc.RemoveProductAsync(id, productId, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
    }

    private static void Reports(RouteGroupBuilder admin)
    {
        admin.MapGet("reports/sales-summary", async ([FromServices] IShopReport svc, [FromQuery] DateTime from, [FromQuery] DateTime to, [FromQuery] string? groupBy, CancellationToken ct) =>
        {
            var r = await svc.GetSalesSummaryAsync(from, to, groupBy ?? "day", ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("reports/orders-count", async ([FromServices] IShopReport svc, [FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] string? status, CancellationToken ct) =>
        {
            var r = await svc.GetOrdersCountAsync(from, to, status, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("reports/top-products", async ([FromServices] IShopReport svc, [FromQuery] DateTime from, [FromQuery] DateTime to, [FromQuery] int limit, CancellationToken ct) =>
        {
            var r = await svc.GetTopProductsAsync(from, to, limit > 0 ? limit : 10, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("reports/orders-by-status", async ([FromServices] IShopReport svc, [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct) =>
        {
            var r = await svc.GetOrdersByStatusAsync(from, to, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("reports/export/orders", async ([FromServices] IShopReport svc, [FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] string? status, [FromQuery] string format, CancellationToken ct) =>
        {
            var r = await svc.ExportOrdersAsync(from, to, status, format ?? "csv", ct);
            if (!r.Success) return Results.Json(r, statusCode: (int)r.Status);
            return Results.File((r.Object as System.IO.Stream)!, "text/csv", "orders.csv");
        });
    }

    private static void SmsBulk(RouteGroupBuilder admin)
    {
        admin.MapPost("sms/bulk", async ([FromServices] ISmsBulk svc, [FromBody] Landing.Application.Features.Shop.SmsBulk.DTOs.SmsBulkDto.CreateSmsBulkDto dto, CancellationToken ct) =>
        {
            var r = await svc.CreateAndEnqueueAsync(dto, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("sms/bulk", async ([FromServices] ISmsBulk svc, [FromQuery] int take, [FromQuery] int skip, CancellationToken ct) =>
        {
            var r = await svc.GetPagedAsync(take, skip, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
        admin.MapGet("sms/bulk/{id:guid}", async ([FromServices] ISmsBulk svc, Guid id, CancellationToken ct) =>
        {
            var r = await svc.GetByIdAsync(id, ct);
            return r.Success ? Results.Ok(r) : Results.Json(r, statusCode: (int)r.Status);
        });
    }
}
