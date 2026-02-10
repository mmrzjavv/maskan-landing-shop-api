namespace Landing.Application.Features.Shop.Reports.DTOs;

public static class ShopReportDto
{
    public class SalesSummaryDto
    {
        public decimal TotalRevenue { get; set; }
        public int OrderCount { get; set; }
        public List<SalesSeriesPointDto>? Series { get; set; }
    }

    public class SalesSeriesPointDto
    {
        public string Label { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public int Count { get; set; }
    }

    public class TopProductDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
    }

    public class OrdersByStatusDto
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
