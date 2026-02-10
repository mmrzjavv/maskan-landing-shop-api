using Carter;
using Carter.OpenApi;
using Landing.Application.Common.Interfaces.Services;
using Landing.Application.Features.Categories;
using Landing.Application.Features.Categories.DTOs;
using Landing.Application.Features.Contact;
using Landing.Application.Features.Contact.DTOs;
using Landing.Application.Features.Faq;
using Landing.Application.Features.Faq.DTOs;
using Landing.Application.Features.FaqType;
using Landing.Application.Features.FaqType.DTOs;
using Landing.Application.Features.Guide;
using Landing.Application.Features.Guide.DTOs;
using Landing.Application.Features.JobRequest;
using Landing.Application.Features.JobRequest.DTOs;
using Landing.Application.Features.Jobs;
using Landing.Application.Features.Jobs.DTOs;
using Landing.Application.Features.JobSection;
using Landing.Application.Features.JobSection.DTOs;
using Landing.Application.Features.Magazine;
using Landing.Application.Features.Magazine.DTOs;
using Landing.Application.Features.MultiMedia;
using Landing.Application.Features.MultiMedia.DTOs;
using Landing.Application.Features.Reports;
using Landing.Application.Features.Reports.DTOs;
using Landing.Application.Features.Review;
using Landing.Application.Features.Review.DTOs;
using Landing.Application.Features.SocialNetwork;
using Landing.Application.Features.SocialNetwork.DTOs;
using Landing.Application.Features.Users;
using Landing.Application.Features.Users.DTOs;
using Landing.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Landing.Api.Endpoint.Modules;

public class ReportEndpoints : ICarterModule
{
    private string GetCurrentUserId(HttpContext httpContext)
    {
        return httpContext.Items["UserId"]?.ToString() ?? "Anonymous";
    }

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/report")
            .WithTags("Report")
            .IncludeInOpenApi();

        // Report generation endpoints
        group.MapGet("/comprehensive", GenerateComprehensiveReport).AllowAnonymous();
        group.MapGet("/user-activity", GenerateUserActivityReport).AllowAnonymous();
        group.MapGet("/content", GenerateContentReport).AllowAnonymous();
        group.MapGet("/jobs", GenerateJobReport).AllowAnonymous();

        // Comprehensive search endpoints
        group.MapGet("/search/users", SearchUsers).AllowAnonymous();
        group.MapGet("/search/users/count", SearchUsersCount).AllowAnonymous();
        group.MapGet("/search/categories", SearchCategories).AllowAnonymous();
        group.MapGet("/search/categories/count", SearchCategoriesCount).AllowAnonymous();
        group.MapGet("/search/contacts", SearchContacts).AllowAnonymous();
        group.MapGet("/search/contacts/count", SearchContactsCount).AllowAnonymous();
        group.MapGet("/search/faqs", SearchFaqs).AllowAnonymous();
        group.MapGet("/search/faqs/count", SearchFaqsCount).AllowAnonymous();
        group.MapGet("/search/faq-types", SearchFaqTypes).AllowAnonymous();
        group.MapGet("/search/faq-types/count", SearchFaqTypesCount).AllowAnonymous();
        group.MapGet("/search/guides", SearchGuides).AllowAnonymous();
        group.MapGet("/search/guides/count", SearchGuidesCount).AllowAnonymous();
        group.MapGet("/search/job-requests", SearchJobRequests).AllowAnonymous();
        group.MapGet("/search/job-requests/count", SearchJobRequestsCount).AllowAnonymous();
        group.MapGet("/search/job-sections", SearchJobSections).AllowAnonymous();
        group.MapGet("/search/job-sections/count", SearchJobSectionsCount).AllowAnonymous();
        group.MapGet("/search/jobs", SearchJobs).AllowAnonymous();
        group.MapGet("/search/jobs/count", SearchJobsCount).AllowAnonymous();
        group.MapGet("/search/magazines", SearchMagazines).AllowAnonymous();
        group.MapGet("/search/magazines/count", SearchMagazinesCount).AllowAnonymous();
        group.MapGet("/search/multimedia", SearchMultiMedia).AllowAnonymous();
        group.MapGet("/search/multimedia/count", SearchMultiMediaCount).AllowAnonymous();
        group.MapGet("/search/reviews", SearchReviews).AllowAnonymous();
        group.MapGet("/search/reviews/count", SearchReviewsCount).AllowAnonymous();
        group.MapGet("/search/social-networks", SearchSocialNetworks).AllowAnonymous();
        group.MapGet("/search/social-networks/count", SearchSocialNetworksCount).AllowAnonymous();
    }

    private IResult HandleResult(dynamic result)
    {
        return !result.Success 
            ? Results.Json(result, statusCode: (int)result.Status) 
            : Results.Ok(result);
    }

    // Report generation methods
    private async Task<IResult> GenerateComprehensiveReport(
        [FromServices] IReportService reportService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "GenerateComprehensiveReport", "Report", null, $"DateRange: {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}");
        var dateRange = new ReportDto.DateRangeDto
        {
            StartDate = startDate,
            EndDate = endDate
        };
        var result = await reportService.GenerateComprehensiveReportAsync(dateRange);
        return HandleResult(result);
    }

    private async Task<IResult> GenerateUserActivityReport(
        [FromServices] IReportService reportService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "GenerateUserActivityReport", "Report", null, $"DateRange: {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}");
        var dateRange = new ReportDto.DateRangeDto
        {
            StartDate = startDate,
            EndDate = endDate
        };
        var result = await reportService.GenerateUserActivityReportAsync(dateRange);
        return HandleResult(result);
    }

    private async Task<IResult> GenerateContentReport(
        [FromServices] IReportService reportService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "GenerateContentReport", "Report", null, $"DateRange: {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}");
        var dateRange = new ReportDto.DateRangeDto
        {
            StartDate = startDate,
            EndDate = endDate
        };
        var result = await reportService.GenerateContentReportAsync(dateRange);
        return HandleResult(result);
    }

    private async Task<IResult> GenerateJobReport(
        [FromServices] IReportService reportService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "GenerateJobReport", "Report", null, $"DateRange: {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}");
        var dateRange = new ReportDto.DateRangeDto
        {
            StartDate = startDate,
            EndDate = endDate
        };
        var result = await reportService.GenerateJobReportAsync(dateRange);
        return HandleResult(result);
    }

    // Comprehensive search methods
    private async Task<IResult> SearchUsers(
        [FromServices] IUser userService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? searchTerm,
        [FromQuery] UserRole? role,
        [FromQuery] bool? active,
        [FromQuery] string? include, 
        [FromQuery] int take = 10, 
        [FromQuery] int skip = 0)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchUsers", "Report", null, $"Take: {take}, Skip: {skip}");
        
        var search = new UserDto.UserSearchDto
        {
            SearchTerm = searchTerm,
            Role = role,
            Active = active
        };
        
        var result = await userService.SearchAsync(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> SearchUsersCount(
        [FromServices] IUser userService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? searchTerm,
        [FromQuery] UserRole? role,
        [FromQuery] bool? active,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchUsersCount", "Report");
        
        var search = new UserDto.UserSearchDto
        {
            SearchTerm = searchTerm,
            Role = role,
            Active = active
        };
        
        var result = await userService.SearchCountAsync(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> SearchCategories(
        [FromServices] ICategory categoryService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? title,
        [FromQuery] int? magazineType,
        [FromQuery] string? description,
        [FromQuery] Guid? id,
        [FromQuery] DateTime? createDate,
        [FromQuery] DateTime? modifyDate,
        [FromQuery] string? include, 
        [FromQuery] int take = 10, 
        [FromQuery] int skip = 0)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchCategories", "Report", null, $"Take: {take}, Skip: {skip}");
        
        var search = new CategoryDto.CategorySearchDto
        {
            Title = title,
            MagazineType = magazineType,
            Description = description,
            Id = id,
            CreateDate = createDate,
            ModifyDate = modifyDate
        };
        
        var result = await categoryService.CategorySearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> SearchCategoriesCount(
        [FromServices] ICategory categoryService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? title,
        [FromQuery] int? magazineType,
        [FromQuery] string? description,
        [FromQuery] Guid? id,
        [FromQuery] DateTime? createDate,
        [FromQuery] DateTime? modifyDate,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchCategoriesCount", "Report");
        
        var search = new CategoryDto.CategorySearchDto
        {
            Title = title,
            MagazineType = magazineType,
            Description = description,
            Id = id,
            CreateDate = createDate,
            ModifyDate = modifyDate
        };
        
        var result = await categoryService.CategorySearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> SearchContacts(
        [FromServices] IContact contactService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? name,
        [FromQuery] string? lastName,
        [FromQuery] string? mobileNo,
        [FromQuery] string? email,
        [FromQuery] string? description,
        [FromQuery] bool? isCheck,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include, 
        [FromQuery] int take = 10, 
        [FromQuery] int skip = 0)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchContacts", "Report", null, $"Take: {take}, Skip: {skip}");
        
        var search = new ContactDto.ContactSearchDto
        {
            Id = id,
            Name = name,
            LastName = lastName,
            MobileNo = mobileNo,
            Email = email,
            Description = description,
            IsCheck = isCheck,
            CreateDate = createDate
        };
        
        var result = await contactService.ContactRequestSearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> SearchContactsCount(
        [FromServices] IContact contactService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? name,
        [FromQuery] string? lastName,
        [FromQuery] string? mobileNo,
        [FromQuery] string? email,
        [FromQuery] string? description,
        [FromQuery] bool? isCheck,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchContactsCount", "Report");
        
        var search = new ContactDto.ContactSearchDto
        {
            Id = id,
            Name = name,
            LastName = lastName,
            MobileNo = mobileNo,
            Email = email,
            Description = description,
            IsCheck = isCheck,
            CreateDate = createDate
        };
        
        var result = await contactService.ContactRequestSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> SearchFaqs(
        [FromServices] IFaq faqService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? faqTitle,
        [FromQuery] string? faqAnswer,
        [FromQuery] bool? active,
        [FromQuery] Guid? faqTypeId,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include, 
        [FromQuery] int take = 10, 
        [FromQuery] int skip = 0)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchFaqs", "Report", null, $"Take: {take}, Skip: {skip}");
        
        var search = new FaqDto.FaqSearchDto
        {
            Id = id,
            FaqTitle = faqTitle,
            FaqAnswer = faqAnswer,
            Active = active,
            FaqTypeId = faqTypeId,
            CreateDate = createDate
        };
        
        var result = await faqService.FaqSearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> SearchFaqsCount(
        [FromServices] IFaq faqService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? faqTitle,
        [FromQuery] string? faqAnswer,
        [FromQuery] bool? active,
        [FromQuery] Guid? faqTypeId,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchFaqsCount", "Report");
        
        var search = new FaqDto.FaqSearchDto
        {
            Id = id,
            FaqTitle = faqTitle,
            FaqAnswer = faqAnswer,
            Active = active,
            FaqTypeId = faqTypeId,
            CreateDate = createDate
        };
        
        var result = await faqService.FaqSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> SearchFaqTypes(
        [FromServices] IFaqType faqTypeService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? displayName,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include, 
        [FromQuery] int take = 10, 
        [FromQuery] int skip = 0)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchFaqTypes", "Report", null, $"Take: {take}, Skip: {skip}");
        
        var search = new FaqTypeDto.FaqTypeSearchDto
        {
            Id = id,
            DisplayName = displayName,
            CreateDate = createDate
        };
        
        var result = await faqTypeService.FaqTypeSearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> SearchFaqTypesCount(
        [FromServices] IFaqType faqTypeService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? displayName,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchFaqTypesCount", "Report");
        
        var search = new FaqTypeDto.FaqTypeSearchDto
        {
            Id = id,
            DisplayName = displayName,
            CreateDate = createDate
        };
        
        var result = await faqTypeService.FaqTypeSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> SearchGuides(
        [FromServices] IGuide guideService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? title,
        [FromQuery] string? include, 
        [FromQuery] int take = 10, 
        [FromQuery] int skip = 0)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchGuides", "Report", null, $"Take: {take}, Skip: {skip}");
        
        var search = new GuideDto.GuideSearchDto
        {
            Title = title
        };
        
        var result = await guideService.GuideSearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> SearchGuidesCount(
        [FromServices] IGuide guideService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? title,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchGuidesCount", "Report");
        
        var search = new GuideDto.GuideSearchDto
        {
            Title = title
        };
        
        var result = await guideService.GuideSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> SearchJobRequests(
        [FromServices] IJobRequest jobRequestService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? applicantName,
        [FromQuery] string? applicantLastname,
        [FromQuery] string? applicantMobileNumber,
        [FromQuery] string? applicantMail,
        [FromQuery] string? applicantDescription,
        [FromQuery] Guid? jobId,
        [FromQuery] int? state,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include, 
        [FromQuery] int take = 10, 
        [FromQuery] int skip = 0)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchJobRequests", "Report", null, $"Take: {take}, Skip: {skip}");
        
        var search = new JobRequestDto.JobRequestSearchDto
        {
            Id = id,
            ApplicantName = applicantName,
            ApplicantLastname = applicantLastname,
            ApplicantMobileNumber = applicantMobileNumber,
            ApplicantMail = applicantMail,
            ApplicantDescription = applicantDescription,
            JobId = jobId,
            State = state,
            CreateDate = createDate
        };
        
        var result = await jobRequestService.JobRequestSearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> SearchJobRequestsCount(
        [FromServices] IJobRequest jobRequestService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? applicantName,
        [FromQuery] string? applicantLastname,
        [FromQuery] string? applicantMobileNumber,
        [FromQuery] string? applicantMail,
        [FromQuery] string? applicantDescription,
        [FromQuery] Guid? jobId,
        [FromQuery] int? state,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchJobRequestsCount", "Report");
        
        var search = new JobRequestDto.JobRequestSearchDto
        {
            Id = id,
            ApplicantName = applicantName,
            ApplicantLastname = applicantLastname,
            ApplicantMobileNumber = applicantMobileNumber,
            ApplicantMail = applicantMail,
            ApplicantDescription = applicantDescription,
            JobId = jobId,
            State = state,
            CreateDate = createDate
        };
        
        var result = await jobRequestService.JobRequestSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> SearchJobSections(
        [FromServices] IJobSection jobSectionService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? jobSectionName,
        [FromQuery] string? include, 
        [FromQuery] int take = 10, 
        [FromQuery] int skip = 0)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchJobSections", "Report", null, $"Take: {take}, Skip: {skip}");
        
        var search = new JobSectionDto.JobSectionSearchDto
        {
            JobSectionName = jobSectionName
        };
        
        var result = await jobSectionService.JobSectionSearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> SearchJobSectionsCount(
        [FromServices] IJobSection jobSectionService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? jobSectionName,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchJobSectionsCount", "Report");
        
        var search = new JobSectionDto.JobSectionSearchDto
        {
            JobSectionName = jobSectionName
        };
        
        var result = await jobSectionService.JobSectionSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> SearchJobs(
        [FromServices] IJobs jobService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? title,
        [FromQuery] string? description,
        [FromQuery] string? requirement,
        [FromQuery] bool? active,
        [FromQuery] Guid? jobSectionId,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include, 
        [FromQuery] int take = 10, 
        [FromQuery] int skip = 0)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchJobs", "Report", null, $"Take: {take}, Skip: {skip}");
        
        var search = new JobsDto.JobsSearchDto
        {
            Id = id,
            Title = title,
            Description = description,
            Requirement = requirement,
            Active = active,
            JobSectionId = jobSectionId,
            CreateDate = createDate
        };
        
        var result = await jobService.JobSearrch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> SearchJobsCount(
        [FromServices] IJobs jobService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? title,
        [FromQuery] string? description,
        [FromQuery] string? requirement,
        [FromQuery] bool? active,
        [FromQuery] Guid? jobSectionId,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchJobsCount", "Report");
        
        var search = new JobsDto.JobsSearchDto
        {
            Id = id,
            Title = title,
            Description = description,
            Requirement = requirement,
            Active = active,
            JobSectionId = jobSectionId,
            CreateDate = createDate
        };
        
        var result = await jobService.JobSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> SearchMagazines(
        [FromServices] IMagazine magazineService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? title,
        [FromQuery] string? text,
        [FromQuery] bool? active,
        [FromQuery] int type,
        [FromQuery] DateTime? createDate,
        [FromQuery] Guid categoryId, 
        [FromQuery] string? include, 
        [FromQuery] int take = 10, 
        [FromQuery] int skip = 0)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchMagazines", "Report", null, $"CategoryId: {categoryId}, Take: {take}, Skip: {skip}");
        
        var search = new MagazineDto.MagazineSearchDto
        {
            Id = id,
            Title = title,
            Text = text,
            Active = active,
            Type = type,
            CreateDate = createDate
        };
        
        var result = await magazineService.MagazineSearch(search, include, categoryId, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> SearchMagazinesCount(
        [FromServices] IMagazine magazineService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? title,
        [FromQuery] string? text,
        [FromQuery] bool? active,
        [FromQuery] int type,
        [FromQuery] DateTime? createDate,
        [FromQuery] Guid categoryId, 
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchMagazinesCount", "Report", null, $"CategoryId: {categoryId}");
        
        var search = new MagazineDto.MagazineSearchDto
        {
            Id = id,
            Title = title,
            Text = text,
            Active = active,
            Type = type,
            CreateDate = createDate
        };
        
        var result = await magazineService.MagazineSearchCount(search, include, categoryId);
        return HandleResult(result);
    }

    private async Task<IResult> SearchMultiMedia(
        [FromServices] IMultiMedia multiMediaService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? description,
        [FromQuery] string? include, 
        [FromQuery] int take = 10, 
        [FromQuery] int skip = 0)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchMultiMedia", "Report", null, $"Take: {take}, Skip: {skip}");
        
        var search = new MultiMediaDto.MultiMediaSearchDto
        {
            Description = description
        };
        
        var result = await multiMediaService.MultiMediaSearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> SearchMultiMediaCount(
        [FromServices] IMultiMedia multiMediaService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] string? description,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchMultiMediaCount", "Report");
        
        var search = new MultiMediaDto.MultiMediaSearchDto
        {
            Description = description
        };
        
        var result = await multiMediaService.MultiMediaSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> SearchReviews(
        [FromServices] IReview reviewService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? fullname,
        [FromQuery] string? mobile,
        [FromQuery] string? text,
        [FromQuery] string? answer,
        [FromQuery] int? rate,
        [FromQuery] bool? isAccept,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include, 
        [FromQuery] int take = 10, 
        [FromQuery] int skip = 0)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchReviews", "Report", null, $"Take: {take}, Skip: {skip}");
        
        var search = new ReviewDto.ReviewSearchDto
        {
            Id = id,
            Fullname = fullname,
            Mobile = mobile,
            Text = text,
            Answer = answer,
            Rate = rate,
            IsAccept = isAccept,
            CreateDate = createDate
        };
        
        var result = await reviewService.ReviewSearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> SearchReviewsCount(
        [FromServices] IReview reviewService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? fullname,
        [FromQuery] string? mobile,
        [FromQuery] string? text,
        [FromQuery] string? answer,
        [FromQuery] int? rate,
        [FromQuery] bool? isAccept,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchReviewsCount", "Report");
        
        var search = new ReviewDto.ReviewSearchDto
        {
            Id = id,
            Fullname = fullname,
            Mobile = mobile,
            Text = text,
            Answer = answer,
            Rate = rate,
            IsAccept = isAccept,
            CreateDate = createDate
        };
        
        var result = await reviewService.ReviewSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> SearchSocialNetworks(
        [FromServices] ISocialNetwork socialNetworkService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? title,
        [FromQuery] string? url,
        [FromQuery] int? type,
        [FromQuery] int? order,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include, 
        [FromQuery] int take = 10, 
        [FromQuery] int skip = 0, 
        [FromQuery] bool orderByDescending = false, 
        [FromQuery] string? orderByProperty = null)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchSocialNetworks", "Report", null, $"Take: {take}, Skip: {skip}, OrderByDesc: {orderByDescending}");
        
        var search = new SocialNetworkDto.SocialNetworkSearchDto
        {
            Id = id,
            Title = title,
            Url = url,
            Type = type,
            Order = order,
            CreateDate = createDate
        };
        
        var result = await socialNetworkService.SocialNetworkSearch(search, include, skip, take, orderByDescending, orderByProperty);
        return HandleResult(result);
    }

    private async Task<IResult> SearchSocialNetworksCount(
        [FromServices] ISocialNetwork socialNetworkService,
        [FromServices] ILoggingService loggingService,
        IHttpContextAccessor httpContextAccessor,
        [FromQuery] Guid? id,
        [FromQuery] string? title,
        [FromQuery] string? url,
        [FromQuery] int? type,
        [FromQuery] int? order,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include)
    {
        var currentUserId = GetCurrentUserId(httpContextAccessor.HttpContext!);
        loggingService.LogUserActivity(currentUserId, "SearchSocialNetworksCount", "Report");
        
        var search = new SocialNetworkDto.SocialNetworkSearchDto
        {
            Id = id,
            Title = title,
            Url = url,
            Type = type,
            Order = order,
            CreateDate = createDate
        };
        
        var result = await socialNetworkService.SocialNetworkSearchCount(search, include);
        return HandleResult(result);
    }
}
