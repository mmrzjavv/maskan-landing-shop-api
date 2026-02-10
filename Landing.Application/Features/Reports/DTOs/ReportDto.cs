namespace Landing.Application.Features.Reports.DTOs;

public class ReportDto
{
    public record DateRangeDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public record EntityCountReportDto
    {
        public string EntityName { get; set; } = string.Empty;
        public int TotalCount { get; set; }
        public int ActiveCount { get; set; }
        public int InactiveCount { get; set; }
        public DateTime? LastCreated { get; set; }
        public DateTime? LastModified { get; set; }
    }

    public record UserActivityReportDto
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int InactiveUsers { get; set; }
        public int UsersWithRoles { get; set; }
        public DateTime? LastUserCreated { get; set; }
        public DateTime? LastUserLogin { get; set; }
    }

    public record ContentReportDto
    {
        public int TotalFaqs { get; set; }
        public int TotalFaqTypes { get; set; }
        public int TotalMagazinesType1 { get; set; }
        public int TotalMagazinesType2 { get; set; }
        public int TotalMagazinesType3 { get; set; }
        public int TotalMagazinesType4 { get; set; }
        public int TotalUsers { get; set; }
        public int TotalGuides { get; set; }
        public int TotalMultiMedia { get; set; }
        public int TotalContactRequestChecked { get; set; }
        public int TotalContactRequestUnChecked { get; set; }
        public int TotalJobRequestUnChecked { get; set; }
        public int TotalJobs { get; set; }
        public int TotalCheckedReview { get; set; }
        public int TotalReviewsUnChecked { get; set; }
    }

    public record JobReportDto
    {
        public int TotalJobs { get; set; }
        public int ActiveJobs { get; set; }
        public int TotalJobSections { get; set; }
        public int TotalJobRequests { get; set; }
        public int PendingJobRequests { get; set; }
        public int ApprovedJobRequests { get; set; }
        public int RejectedJobRequests { get; set; }
        public DateTime? LastJobCreated { get; set; }
        public DateTime? LastJobRequestCreated { get; set; }
    }

    public record EngagementReportDto
    {
        public int TotalViews { get; set; }
        public int TotalReviews { get; set; }
        public int ApprovedReviews { get; set; }
        public int PendingReviews { get; set; }
        public int TotalContactRequests { get; set; }
        public int CheckedContactRequests { get; set; }
        public int UncheckedContactRequests { get; set; }
        public DateTime? LastView { get; set; }
        public DateTime? LastReview { get; set; }
        public DateTime? LastContactRequest { get; set; }
    }

    public record SystemHealthReportDto
    {
        public int TotalEntities { get; set; }
        public int TotalActiveEntities { get; set; }
        public int TotalInactiveEntities { get; set; }
        public DateTime? LastSystemActivity { get; set; }
        public Dictionary<string, int> EntityCounts { get; set; } = new();
    }

    public record ComprehensiveReportDto
    {
        public UserActivityReportDto UserActivity { get; set; } = new();
        public ContentReportDto Content { get; set; } = new();
        public JobReportDto Jobs { get; set; } = new();
        public EngagementReportDto Engagement { get; set; } = new();
        public SystemHealthReportDto SystemHealth { get; set; } = new();
        public DateTime ReportGeneratedAt { get; set; } = DateTime.UtcNow;
        public DateRangeDto DateRange { get; set; } = new();
    }
}