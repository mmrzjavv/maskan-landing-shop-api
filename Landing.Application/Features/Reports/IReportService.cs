using Landing.Application.Common.Models;
using Landing.Application.Features.Reports.DTOs;

namespace Landing.Application.Features.Reports;
public interface IReportService
{
    Task<OperationResult<ReportDto.ComprehensiveReportDto?>> GenerateComprehensiveReportAsync(ReportDto.DateRangeDto dateRange);
    Task<OperationResult<ReportDto.UserActivityReportDto?>> GenerateUserActivityReportAsync(ReportDto.DateRangeDto dateRange);
    Task<OperationResult<ReportDto.ContentReportDto?>> GenerateContentReportAsync(ReportDto.DateRangeDto dateRange);
    Task<OperationResult<ReportDto.JobReportDto?>> GenerateJobReportAsync(ReportDto.DateRangeDto dateRange);
    Task<OperationResult<ReportDto.EngagementReportDto?>> GenerateEngagementReportAsync(ReportDto.DateRangeDto dateRange);
    Task<OperationResult<ReportDto.SystemHealthReportDto?>> GenerateSystemHealthReportAsync(ReportDto.DateRangeDto dateRange);
    Task<OperationResult<List<ReportDto.EntityCountReportDto>?>> GenerateEntityCountReportsAsync(ReportDto.DateRangeDto dateRange);
    Task<OperationResult<Dictionary<string, int>?>> GenerateCustomEntityReportAsync(List<string> entityTypes, ReportDto.DateRangeDto dateRange);
}