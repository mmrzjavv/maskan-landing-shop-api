using Landing.Domain.Enums;

namespace Landing.Application.Features.Shop.SmsBulk.DTOs;

public static class SmsBulkDto
{
    public class CreateSmsBulkDto
    {
        public string Message { get; set; } = string.Empty;
        public SmsTargetType TargetType { get; set; }
        public string? FiltersJson { get; set; }
    }

    public class GetSmsBulkDto
    {
        public Guid Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public SmsTargetType TargetType { get; set; }
        public int TotalRecipients { get; set; }
        public int SentCount { get; set; }
        public int FailedCount { get; set; }
        public SmsCampaignStatus Status { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
