using Landing.Application.Common.Models;
using Landing.Application.Features.Reports.DTOs;
using Landing.Domain.Entities.Accounting.Users;
using Landing.Domain.Entities.Base;
using Landing.Domain.Entities.Contact;
using Landing.Domain.Entities.Multimedia;
using Landing.Domain.Entities.Review;
using Landing.Domain.Entities.views;
using Landing.Domain.Interfaces.Repositories;
using Landing.Domain.Interfaces.Services;

namespace Landing.Application.Features.Reports.Services;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IGenericSearchService _genericSearchService;

    public ReportService(IUnitOfWork unitOfWork, IGenericSearchService genericSearchService)
    {
        _unitOfWork = unitOfWork;
        _genericSearchService = genericSearchService;
    }

    public async Task<OperationResult<ReportDto.ComprehensiveReportDto?>> GenerateComprehensiveReportAsync(
        ReportDto.DateRangeDto dateRange)
    {
        var operationResult = new OperationResult<ReportDto.ComprehensiveReportDto?>("GenerateComprehensiveReport");
        try
        {
            var userActivityTask = GenerateUserActivityReportAsync(dateRange);
            var contentTask = GenerateContentReportAsync(dateRange);
            var jobTask = GenerateJobReportAsync(dateRange);
            var engagementTask = GenerateEngagementReportAsync(dateRange);
            var systemHealthTask = GenerateSystemHealthReportAsync(dateRange);
            await Task.WhenAll(userActivityTask, contentTask, jobTask, engagementTask, systemHealthTask);
            var comprehensiveReport = new ReportDto.ComprehensiveReportDto
            {
                UserActivity = userActivityTask.Result.Object ?? new ReportDto.UserActivityReportDto(),
                Content = contentTask.Result.Object ?? new ReportDto.ContentReportDto(),
                Jobs = jobTask.Result.Object ?? new ReportDto.JobReportDto(),
                Engagement = engagementTask.Result.Object ?? new ReportDto.EngagementReportDto(),
                SystemHealth = systemHealthTask.Result.Object ?? new ReportDto.SystemHealthReportDto(),
                DateRange = dateRange
            };
            return operationResult.Succeed("گزارش جامع با موفقیت تولید شد", System.Net.HttpStatusCode.OK,
                comprehensiveReport);
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در تولید گزارش جامع", ex.Message,
                System.Net.HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<ReportDto.UserActivityReportDto?>> GenerateUserActivityReportAsync(
        ReportDto.DateRangeDto dateRange)
    {
        var operationResult = new OperationResult<ReportDto.UserActivityReportDto?>("GenerateUserActivityReport");
        try
        {
            var searchTerms = new Dictionary<string, string>();
            var totalUsers = await _genericSearchService.CountAsync<User>(searchTerms, null, true,
                dateRange.StartDate, dateRange.EndDate);
            searchTerms["Active"] = "true";
            var activeUsers = await _genericSearchService.CountAsync<User>(searchTerms, null, true,
                dateRange.StartDate, dateRange.EndDate);
            searchTerms["Active"] = "false";
            var inactiveUsers = await _genericSearchService.CountAsync<User>(searchTerms, null, true,
                dateRange.StartDate, dateRange.EndDate);
            var lastUserCreated = await _unitOfWork.GetAllAsync<User>(orderBy: "CreateDate", orderByDescending: true);
            var lastUserLogin = await _unitOfWork.GetAllAsync<User>(orderBy: "ModifyDate", orderByDescending: true);
            var report = new ReportDto.UserActivityReportDto
            {
                TotalUsers = totalUsers,
                ActiveUsers = activeUsers,
                InactiveUsers = inactiveUsers,
                LastUserCreated = lastUserCreated.FirstOrDefault()?.CreateDate,
                LastUserLogin = lastUserLogin.FirstOrDefault()?.ModifyDate
            };
            return operationResult.Succeed("گزارش فعالیت کاربران با موفقیت تولید شد", System.Net.HttpStatusCode.OK,
                report);
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در تولید گزارش فعالیت کاربران", ex.Message,
                System.Net.HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<ReportDto.ContentReportDto?>> GenerateContentReportAsync(
        ReportDto.DateRangeDto dateRange)
    {
        var operationResult = new OperationResult<ReportDto.ContentReportDto?>("GenerateContentReport");
        try
        {
            var searchTerms = new Dictionary<string, string>();
            
            var totalFaqs = await _genericSearchService.CountAsync<Domain.Entities.Faq.Faq>(searchTerms, null,
                true, dateRange.StartDate, dateRange.EndDate);
            
            var totalFaqTypes = await _genericSearchService.CountAsync<Domain.Entities.FaqType.FaqType>(searchTerms,
                null, true, dateRange.StartDate, dateRange.EndDate);
            
            var totalJobs = await _genericSearchService.CountAsync<Domain.Entities.Job.Jobs.Job>(searchTerms,
                null, true, dateRange.StartDate, dateRange.EndDate);

            var totalGuides = await _genericSearchService.CountAsync<Domain.Entities.Guide.Guide>(searchTerms,
                null, true, dateRange.StartDate, dateRange.EndDate);
            
            var totalMultiMedia = await _genericSearchService.CountAsync<Multimedia>(searchTerms,
                null, true, dateRange.StartDate, dateRange.EndDate);
            
            var totalUsers = await _genericSearchService.CountAsync<Domain.Entities.Accounting.Users.User>(searchTerms,
                null, true, dateRange.StartDate, dateRange.EndDate);
            
            var totalMagazines =
                await _genericSearchService.SearchAsync<Domain.Entities.Magazines.Magazine.Magazine>(searchTerms,
                    null, true, startDate: dateRange.StartDate, endDate: dateRange.EndDate);
            var magazinesType1 = totalMagazines.Count(x => x.Type == 1);
            var magazinesType2 = totalMagazines.Count(x => x.Type == 2);
            var magazinesType3 = totalMagazines.Count(x => x.Type == 3);
            var magazinesType4 = totalMagazines.Count(x => x.Type == 4);

            var totalReviews = await _genericSearchService.SearchAsync<Reviews>(searchTerms, null,
                true, startDate: dateRange.StartDate, endDate: dateRange.EndDate);
            var totalUncheckedReviews = totalReviews.Count(x => x.IsAccept == false);
            var totalCheckedReviews = totalReviews.Count(x => x.IsAccept == true);
            
            var totalJobRequests = await _genericSearchService.SearchAsync<Domain.Entities.Job.JobRequest.JobRequest>(searchTerms, null,
                true, startDate: dateRange.StartDate, endDate: dateRange.EndDate);
            var totalUncheckedJobRequests = totalJobRequests.Count(x => x.State == 2);
            
            var totalContactRequests = await _genericSearchService.SearchAsync<ContactRequests>(searchTerms, null,
                true, startDate: dateRange.StartDate, endDate: dateRange.EndDate);
            var totalCheckedContactRequests = totalContactRequests.Count(x => x.IsCheck == false);
            var totalUnCheckedContactRequests = totalContactRequests.Count(x => x.IsCheck == true);
            
            
            
            var report = new ReportDto.ContentReportDto
            {
                TotalFaqs = totalFaqs,
                TotalFaqTypes = totalFaqTypes,
                TotalMagazinesType1 = magazinesType1,
                TotalMagazinesType2 = magazinesType2,
                TotalMagazinesType3 = magazinesType3,
                TotalMagazinesType4 = magazinesType4,
                TotalJobRequestUnChecked = totalUncheckedJobRequests,
                TotalJobs = totalJobs,
                TotalGuides = totalGuides,
                TotalMultiMedia = totalMultiMedia,
                TotalContactRequestChecked = totalCheckedContactRequests,
                TotalContactRequestUnChecked = totalUnCheckedContactRequests,
                TotalCheckedReview = totalUncheckedReviews,
                TotalReviewsUnChecked = totalUncheckedReviews,
                TotalUsers = totalUsers,
            };
            return operationResult.Succeed("گزارش محتوا با موفقیت تولید شد", System.Net.HttpStatusCode.OK, report);
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در تولید گزارش محتوا", ex.Message,
                System.Net.HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<ReportDto.JobReportDto?>> GenerateJobReportAsync(ReportDto.DateRangeDto dateRange)
    {
        var operationResult = new OperationResult<ReportDto.JobReportDto?>("GenerateJobReport");
        try
        {
            var searchTerms = new Dictionary<string, string>();
            var totalJobs = await _genericSearchService.CountAsync<Domain.Entities.Job.Jobs.Job>(searchTerms,
                null, true, dateRange.StartDate, dateRange.EndDate);
            var totalJobSections = await _genericSearchService.CountAsync<Domain.Entities.Job.JobSection.JobSection>(
                searchTerms, null, true,
                dateRange.StartDate, dateRange.EndDate);
            var totalJobRequests = await _genericSearchService.CountAsync<Domain.Entities.Job.JobRequest.JobRequest>(
                searchTerms, null, true,
                dateRange.StartDate, dateRange.EndDate);
            searchTerms["Active"] = "true";
            var activeJobs = await _genericSearchService.CountAsync<Domain.Entities.Job.Jobs.Job>(searchTerms,
                null, true, dateRange.StartDate, dateRange.EndDate);
            searchTerms.Clear();
            searchTerms["State"] = "0";
            var pendingJobRequests = await _genericSearchService.CountAsync<Domain.Entities.Job.JobRequest.JobRequest>(
                searchTerms, null, true,
                dateRange.StartDate, dateRange.EndDate);
            searchTerms["State"] = "1";
            var approvedJobRequests = await _genericSearchService.CountAsync<Domain.Entities.Job.JobRequest.JobRequest>(
                searchTerms, null,
                true, dateRange.StartDate, dateRange.EndDate);
            searchTerms["State"] = "2";
            var rejectedJobRequests = await _genericSearchService.CountAsync<Domain.Entities.Job.JobRequest.JobRequest>(
                searchTerms, null,
                true, dateRange.StartDate, dateRange.EndDate);
            var lastJobCreated =
                await _unitOfWork.GetAllAsync<Domain.Entities.Job.Jobs.Job>(orderBy: "CreateDate",
                    orderByDescending: true);
            var lastJobRequestCreated =
                await _unitOfWork.GetAllAsync<Domain.Entities.Job.JobRequest.JobRequest>(orderBy: "CreateDate",
                    orderByDescending: true);
            var report = new ReportDto.JobReportDto
            {
                TotalJobs = totalJobs,
                ActiveJobs = activeJobs,
                TotalJobSections = totalJobSections,
                TotalJobRequests = totalJobRequests,
                PendingJobRequests = pendingJobRequests,
                ApprovedJobRequests = approvedJobRequests,
                RejectedJobRequests = rejectedJobRequests,
                LastJobCreated = lastJobCreated.FirstOrDefault()?.CreateDate,
                LastJobRequestCreated = lastJobRequestCreated.FirstOrDefault()?.CreateDate
            };
            return operationResult.Succeed("گزارش مشاغل با موفقیت تولید شد", System.Net.HttpStatusCode.OK, report);
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در تولید گزارش مشاغل", ex.Message,
                System.Net.HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<ReportDto.EngagementReportDto?>> GenerateEngagementReportAsync(
        ReportDto.DateRangeDto dateRange)
    {
        var operationResult = new OperationResult<ReportDto.EngagementReportDto?>("GenerateEngagementReport");
        try
        {
            var searchTerms = new Dictionary<string, string>();
            var totalViews = await _genericSearchService.CountAsync<Views>(searchTerms, null, true,
                dateRange.StartDate, dateRange.EndDate);
            var totalReviews = await _genericSearchService.CountAsync<Reviews>(searchTerms, null, true,
                dateRange.StartDate, dateRange.EndDate);
            var totalContactRequests = await _genericSearchService.CountAsync<ContactRequests>(searchTerms,
                null, true, dateRange.StartDate, dateRange.EndDate);
            searchTerms["IsAccept"] = "true";
            var approvedReviews = await _genericSearchService.CountAsync<Reviews>(searchTerms, null, true,
                dateRange.StartDate, dateRange.EndDate);
            searchTerms["IsAccept"] = "false";
            var pendingReviews = await _genericSearchService.CountAsync<Reviews>(searchTerms, null, true,
                dateRange.StartDate, dateRange.EndDate);
            searchTerms.Clear();
            searchTerms["IsChecked"] = "true";
            var checkedContactRequests = await _genericSearchService.CountAsync<ContactRequests>(searchTerms,
                null, true, dateRange.StartDate, dateRange.EndDate);
            searchTerms["IsChecked"] = "false";
            var uncheckedContactRequests = await _genericSearchService.CountAsync<ContactRequests>(searchTerms,
                null, true, dateRange.StartDate, dateRange.EndDate);
            var lastView = await _unitOfWork.GetAllAsync<Views>(orderBy: "CreateDate", orderByDescending: true);
            var lastReview = await _unitOfWork.GetAllAsync<Reviews>(orderBy: "CreateDate", orderByDescending: true);
            var lastContactRequest =
                await _unitOfWork.GetAllAsync<ContactRequests>(orderBy: "CreateDate", orderByDescending: true);
            var report = new ReportDto.EngagementReportDto
            {
                TotalViews = totalViews,
                TotalReviews = totalReviews,
                ApprovedReviews = approvedReviews,
                PendingReviews = pendingReviews,
                TotalContactRequests = totalContactRequests,
                CheckedContactRequests = checkedContactRequests,
                UncheckedContactRequests = uncheckedContactRequests,
                LastView = lastView.FirstOrDefault()?.CreateDate,
                LastReview = lastReview.FirstOrDefault()?.CreateDate,
                LastContactRequest = lastContactRequest.FirstOrDefault()?.CreateDate
            };
            return operationResult.Succeed("گزارش تعامل با موفقیت تولید شد", System.Net.HttpStatusCode.OK, report);
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در تولید گزارش تعامل", ex.Message,
                System.Net.HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<ReportDto.SystemHealthReportDto?>> GenerateSystemHealthReportAsync(
        ReportDto.DateRangeDto dateRange)
    {
        var operationResult = new OperationResult<ReportDto.SystemHealthReportDto?>("GenerateSystemHealthReport");
        try
        {
            var entityCounts = new Dictionary<string, int>();
            var searchTerms = new Dictionary<string, string>();
            entityCounts["Users"] = await _genericSearchService.CountAsync<User>(searchTerms, null, true,
                dateRange.StartDate, dateRange.EndDate);
            entityCounts["Faqs"] = await _genericSearchService.CountAsync<Domain.Entities.Faq.Faq>(searchTerms,
                null, true, dateRange.StartDate, dateRange.EndDate);
            entityCounts["FaqTypes"] =
                await _genericSearchService.CountAsync<Domain.Entities.FaqType.FaqType>(searchTerms, null, true,
                    dateRange.StartDate, dateRange.EndDate);
            entityCounts["Magazines"] =
                await _genericSearchService.CountAsync<Domain.Entities.Magazines.Magazine.Magazine>(searchTerms,
                    null, true, dateRange.StartDate, dateRange.EndDate);
            entityCounts["Categories"] =
                await _genericSearchService.CountAsync<Domain.Entities.Magazines.Category.MagazineCategory>(searchTerms,
                    null, true, dateRange.StartDate, dateRange.EndDate);
            entityCounts["Guides"] = await _genericSearchService.CountAsync<Domain.Entities.Guide.Guide>(searchTerms,
                null, true, dateRange.StartDate, dateRange.EndDate);
            entityCounts["MultiMedia"] = await _genericSearchService.CountAsync<Multimedia>(searchTerms, null,
                true, dateRange.StartDate, dateRange.EndDate);
            entityCounts["Jobs"] = await _genericSearchService.CountAsync<Domain.Entities.Job.Jobs.Job>(searchTerms,
                null, true, dateRange.StartDate, dateRange.EndDate);
            entityCounts["JobSections"] =
                await _genericSearchService.CountAsync<Domain.Entities.Job.JobSection.JobSection>(searchTerms, null,
                    true, dateRange.StartDate, dateRange.EndDate);
            entityCounts["JobRequests"] =
                await _genericSearchService.CountAsync<Domain.Entities.Job.JobRequest.JobRequest>(searchTerms, null,
                    true, dateRange.StartDate, dateRange.EndDate);
            entityCounts["Reviews"] = await _genericSearchService.CountAsync<Reviews>(searchTerms, null, true,
                dateRange.StartDate, dateRange.EndDate);
            entityCounts["ContactRequests"] = await _genericSearchService.CountAsync<ContactRequests>(searchTerms,
                null, true, dateRange.StartDate, dateRange.EndDate);
            entityCounts["Views"] = await _genericSearchService.CountAsync<Views>(searchTerms, null, true,
                dateRange.StartDate, dateRange.EndDate);
            entityCounts["SocialNetworks"] =
                await _genericSearchService.CountAsync<Domain.Entities.SocialNetwork.SocialNetwork>(searchTerms,
                    null, true, dateRange.StartDate, dateRange.EndDate);
            var totalEntities = entityCounts.Values.Sum();
            var lastSystemActivity =
                await _unitOfWork.GetAllAsync<Views>(orderBy: "CreateDate", orderByDescending: true);
            var report = new ReportDto.SystemHealthReportDto
            {
                TotalEntities = totalEntities,
                TotalActiveEntities = totalEntities,
                TotalInactiveEntities = 0,
                LastSystemActivity = lastSystemActivity.FirstOrDefault()?.CreateDate,
                EntityCounts = entityCounts
            };
            return operationResult.Succeed("گزارش سلامت سیستم با موفقیت تولید شد", System.Net.HttpStatusCode.OK,
                report);
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در تولید گزارش سلامت سیستم", ex.Message,
                System.Net.HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<ReportDto.EntityCountReportDto>?>> GenerateEntityCountReportsAsync(
        ReportDto.DateRangeDto dateRange)
    {
        var operationResult = new OperationResult<List<ReportDto.EntityCountReportDto>?>("GenerateEntityCountReports");
        try
        {
            var reports = new List<ReportDto.EntityCountReportDto>();
            var searchTerms = new Dictionary<string, string>();
            var entityTypes = new[]
            {
                typeof(User), typeof(Domain.Entities.Faq.Faq), typeof(Domain.Entities.Faq.Faq),
                typeof(Domain.Entities.Magazines.Magazine.Magazine),
                typeof(Domain.Entities.Magazines.Category.MagazineCategory),
                typeof(Domain.Entities.Guide.Guide), typeof(Multimedia),
                typeof(Domain.Entities.Job.Jobs.Job), typeof(Domain.Entities.Job.JobSection.JobSection),
                typeof(Domain.Entities.Job.JobRequest.JobRequest), typeof(Reviews),
                typeof(ContactRequests), typeof(Views), typeof(Domain.Entities.SocialNetwork.SocialNetwork)
            };
            foreach (var entityType in entityTypes)
            {
                var method = typeof(IGenericSearchService).GetMethod("CountAsync");
                var genericMethod = method?.MakeGenericMethod(entityType);
                if (genericMethod != null)
                {
                    var totalCount = (int)await (Task<int>)genericMethod.Invoke(_genericSearchService,
                        new object?[]
                        {
                            searchTerms, null, true, dateRange.StartDate,
                            dateRange.EndDate
                        })!;
                    var report = new ReportDto.EntityCountReportDto
                    {
                        EntityName = entityType.Name,
                        TotalCount = totalCount,
                        ActiveCount = totalCount,
                        InactiveCount = 0,
                        LastCreated = null,
                        LastModified = null
                    };
                    reports.Add(report);
                }
            }

            return operationResult.Succeed("گزارش‌های شمارش موجودیت با موفقیت تولید شد", System.Net.HttpStatusCode.OK,
                reports);
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در تولید گزارش‌های شمارش موجودیت", ex.Message,
                System.Net.HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<Dictionary<string, int>?>> GenerateCustomEntityReportAsync(
        List<string> entityTypes, ReportDto.DateRangeDto dateRange)
    {
        var operationResult = new OperationResult<Dictionary<string, int>?>("GenerateCustomEntityReport");
        try
        {
            var results = new Dictionary<string, int>();
            var searchTerms = new Dictionary<string, string>();
            foreach (var entityTypeName in entityTypes)
            {
                var type = Type.GetType(
                    $"Landing.Domain.Entities.{entityTypeName},{typeof(BaseEntity).Assembly.FullName}");
                if (type != null && typeof(BaseEntity).IsAssignableFrom(type))
                {
                    var method = typeof(IGenericSearchService).GetMethod("CountAsync");
                    var genericMethod = method?.MakeGenericMethod(type);
                    if (genericMethod != null)
                    {
                        var count = (int)await (Task<int>)genericMethod.Invoke(_genericSearchService,
                            new object?[]
                            {
                                searchTerms, null, true, dateRange.StartDate,
                                dateRange.EndDate
                            })!;
                        results[entityTypeName] = count;
                    }
                }
            }

            return operationResult.Succeed("گزارش سفارشی موجودیت با موفقیت تولید شد", System.Net.HttpStatusCode.OK,
                results);
        }
        catch (Exception ex)
        {
            return operationResult.Failed("خطا در تولید گزارش سفارشی موجودیت", ex.Message,
                System.Net.HttpStatusCode.InternalServerError);
        }
    }
}