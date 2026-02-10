using Landing.Application.Common.Models;
using static Landing.Application.Features.Shop.Reports.DTOs.ShopReportDto;

namespace Landing.Application.Features.Shop.Reports;

public interface IShopReport
{
    Task<OperationResult<SalesSummaryDto>> GetSalesSummaryAsync(DateTime from, DateTime to, string? groupBy = "day", CancellationToken cancellationToken = default);
    Task<OperationResult<int>> GetOrdersCountAsync(DateTime? from, DateTime? to, string? status = null, CancellationToken cancellationToken = default);
    Task<OperationResult<List<TopProductDto>>> GetTopProductsAsync(DateTime from, DateTime to, int limit = 10, CancellationToken cancellationToken = default);
    Task<OperationResult<List<OrdersByStatusDto>>> GetOrdersByStatusAsync(DateTime? from, DateTime? to, CancellationToken cancellationToken = default);
    Task<OperationResult<Stream>> ExportOrdersAsync(DateTime? from, DateTime? to, string? status, string format = "csv", CancellationToken cancellationToken = default);
}
