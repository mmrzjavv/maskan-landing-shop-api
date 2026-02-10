using System.Net;
using System.Text;
using Landing.Application.Common.Models;
using Landing.Application.Features.Shop.Reports;
using Landing.Domain.Enums;
using Landing.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using static Landing.Application.Features.Shop.Reports.DTOs.ShopReportDto;

namespace Landing.Infrastructure.Features.Shop.Reports;

public class ShopReportManager : IShopReport
{
    private readonly LandingContext _context;

    public ShopReportManager(LandingContext context)
    {
        _context = context;
    }

    public async Task<OperationResult<SalesSummaryDto>> GetSalesSummaryAsync(DateTime from, DateTime to, string? groupBy = "day", CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<SalesSummaryDto>("SalesSummary");
        try
        {
            var orders = await _context.Orders.AsNoTracking().Where(o => o.Status != OrderStatus.Cancelled && o.CreateDate >= from && o.CreateDate <= to).ToListAsync(cancellationToken);
            var totalRevenue = orders.Sum(o => o.FinalTotal);
            var series = groupBy?.ToLowerInvariant() switch
            {
                "month" => orders.GroupBy(o => new { o.CreateDate.Year, o.CreateDate.Month }).OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month).Select(g => new SalesSeriesPointDto { Label = $"{g.Key.Year}-{g.Key.Month:D2}", Value = g.Sum(x => x.FinalTotal), Count = g.Count() }).ToList(),
                "week" => orders.GroupBy(o => System.Globalization.ISOWeek.GetWeekOfYear(o.CreateDate)).Select(g => new SalesSeriesPointDto { Label = $"W{g.Key}", Value = g.Sum(x => x.FinalTotal), Count = g.Count() }).ToList(),
                _ => orders.GroupBy(o => o.CreateDate.Date).OrderBy(g => g.Key).Select(g => new SalesSeriesPointDto { Label = g.Key.ToString("yyyy-MM-dd"), Value = g.Sum(x => x.FinalTotal), Count = g.Count() }).ToList()
            };
            return op.Succeed("OK", HttpStatusCode.OK, new SalesSummaryDto { TotalRevenue = totalRevenue, OrderCount = orders.Count, Series = series });
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading report", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<int>> GetOrdersCountAsync(DateTime? from, DateTime? to, string? status = null, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<int>("OrdersCount");
        try
        {
            var query = _context.Orders.AsNoTracking().AsQueryable();
            if (from.HasValue) query = query.Where(o => o.CreateDate >= from);
            if (to.HasValue) query = query.Where(o => o.CreateDate <= to);
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrderStatus>(status, true, out var s)) query = query.Where(o => o.Status == s);
            var count = await query.CountAsync(cancellationToken);
            return op.Succeed("OK", HttpStatusCode.OK, count);
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading count", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<TopProductDto>>> GetTopProductsAsync(DateTime from, DateTime to, int limit = 10, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<List<TopProductDto>>("TopProducts");
        try
        {
            var items = await _context.OrderItems.AsNoTracking().Where(oi => oi.Order != null && oi.Order.CreateDate >= from && oi.Order.CreateDate <= to && oi.Order.Status != OrderStatus.Cancelled).GroupBy(oi => new { oi.ProductId, oi.ProductNameSnapshot }).Select(g => new TopProductDto { ProductId = g.Key.ProductId, ProductName = g.Key.ProductNameSnapshot, QuantitySold = g.Sum(x => x.Quantity), Revenue = g.Sum(x => x.Quantity * x.UnitPrice) }).OrderByDescending(x => x.QuantitySold).Take(limit).ToListAsync(cancellationToken);
            return op.Succeed("OK", HttpStatusCode.OK, items);
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading top products", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<OrdersByStatusDto>>> GetOrdersByStatusAsync(DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<List<OrdersByStatusDto>>("OrdersByStatus");
        try
        {
            var query = _context.Orders.AsNoTracking().AsQueryable();
            if (from.HasValue) query = query.Where(o => o.CreateDate >= from);
            if (to.HasValue) query = query.Where(o => o.CreateDate <= to);
            var list = await query.GroupBy(o => o.Status).Select(g => new OrdersByStatusDto { Status = g.Key.ToString(), Count = g.Count() }).ToListAsync(cancellationToken);
            return op.Succeed("OK", HttpStatusCode.OK, list);
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading report", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<Stream>> ExportOrdersAsync(DateTime? from, DateTime? to, string? status, string format = "csv", CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<Stream>("ExportOrders");
        try
        {
            var query = _context.Orders.AsNoTracking().Include(o => o.OrderItems).AsQueryable();
            if (from.HasValue) query = query.Where(o => o.CreateDate >= from);
            if (to.HasValue) query = query.Where(o => o.CreateDate <= to);
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrderStatus>(status, true, out var s)) query = query.Where(o => o.Status == s);
            var orders = await query.OrderByDescending(o => o.CreateDate).ToListAsync(cancellationToken);
            var sb = new StringBuilder();
            sb.AppendLine("OrderId,CreateDate,Status,Total,Discount,FinalTotal,GuestEmail,GuestPhone");
            foreach (var o in orders)
                sb.AppendLine($"{o.Id},{o.CreateDate:O},{o.Status},{o.Total},{o.DiscountAmount},{o.FinalTotal},{o.GuestEmail},{o.GuestPhone}");
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(sb.ToString()));
            return op.Succeed("OK", HttpStatusCode.OK, stream);
        }
        catch (Exception ex)
        {
            return op.Failed("Error exporting", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
}
