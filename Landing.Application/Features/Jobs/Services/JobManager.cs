using System.Net;
using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Domain.Interfaces.Repositories;
using Landing.Domain.Interfaces.Services;
using static Landing.Application.Features.Jobs.DTOs.JobsDto;

namespace Landing.Application.Features.Jobs.Services
{
    public class JobManager : IJobs
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IGenericSearchService _genericSearchService;
        public JobManager(IUnitOfWork unitOfWork, IMapper mapper, IGenericSearchService genericSearchService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _genericSearchService = genericSearchService;
        }
        public async Task<OperationResult<object>> CreateJob(CreateJobsDto job, Guid userId)
        {
            OperationResult<object> op = new("CreateJob");
            try
            {
                var isJobSectionExist = await _unitOfWork.ExistsAsync<Domain.Entities.Job.JobSection.JobSection>(x => x.Id == job.JobSectionId);
                if (!isJobSectionExist)
                {
                    return op.Failed("نوع شغل انتخاب شده معتبر نمیباشد", HttpStatusCode.BadRequest);
                }
                var createJob = await _unitOfWork.CreateAsync<Domain.Entities.Job.Jobs.Job>(new Domain.Entities.Job.Jobs.Job
                {
                    Title = job.Title,
                    Description = job.Description,
                    Requirement = job.Requirement,
                    Active = job.Active,
                    JobSectionId = job.JobSectionId,
                    UserId = userId,
                });
                if (!createJob)
                {
                    return op.Failed("خطا در ثبت اطلاعات");
                }
                return op.Succeed("اطلاعات با موفقیت ثبت شد");
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<object>> DeleteJob(Guid id)
        {
            OperationResult<object> op = new("DeleteJob");
            try
            {
                var isJobExist = await _unitOfWork.ExistsAsync<Domain.Entities.Job.Jobs.Job>(x => x.Id == id);
                if (!isJobExist)
                {
                    return op.Failed("اطلاعات جهت حذف یافت نشد", HttpStatusCode.NotFound);
                }
                var deleteJob = await _unitOfWork.DeleteAsync<Domain.Entities.Job.Jobs.Job>(id);
                if (!deleteJob)
                {
                    return op.Failed("خطا در حذف اطلاعات");
                }
                return op.Succeed("اطلاعات با موفقیت حذف شد");
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<JobsGetDto>> GetJobs(int take, int skip, Guid? id)
        {
            OperationResult<JobsGetDto> op = new("GetJobs");
            try
            {
                if (take <= 0 || skip < 0)
                {
                    return op.Failed("تنظیمات صفحه بندی به اشتباه انجام شده", HttpStatusCode.BadRequest);
                }
                var data = await _unitOfWork.GetPagedListAsync<Domain.Entities.Job.Jobs.Job>(take, skip);
                if (data.Count == 0)
                {
                    return op.Failed("اطلاعات یافت نشد", HttpStatusCode.OK);
                }
                if (id is not null)
                {
                    var isJobSectionExist = await _unitOfWork.ExistsAsync<Domain.Entities.Job.JobSection.JobSection>(x => x.Id == id);
                    if (!isJobSectionExist)
                    {
                        return op.Failed("نوع شغل وارد شده معتبر نمیباشد", HttpStatusCode.BadRequest);
                    }
                    data = data.Where(x => x.JobSectionId == id).ToList();
                }
                return op.Succeed("اطلاعات باموفقیت یافت شد", HttpStatusCode.OK, _mapper.Map<List<JobsGetDto>>(data), data.Count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<JobsGetDto>> JobSearrch(JobsSearchDto search, string? include, int skip, int take)
        {
            var op = new OperationResult<JobsGetDto>("JobSearch");
            try
            {
                var searchTerms = _genericSearchService.CreateDictionaryFromDto(search);
                var result = await _genericSearchService.SearchAsync<Domain.Entities.Job.Jobs.Job>(
                    searchTerms, include, true, skip, take);
                var mappedResult = _mapper.Map<List<JobsGetDto>>(result);
                return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, mappedResult, result.Count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در جستجو", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<int>> JobSearchCount(JobsSearchDto jobsSearchDto, string? include)
        {
            var op = new OperationResult<int>("JobSearchCount");
            try
            {
                var searchTerms = _genericSearchService.CreateDictionaryFromDto(jobsSearchDto);
                var count = await _genericSearchService.CountAsync<Domain.Entities.Job.Jobs.Job>(searchTerms, include);
                return op.Succeed("تعداد با موفقیت محاسبه شد", HttpStatusCode.OK, count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در محاسبه تعداد", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<JobsGetDto?>> GetJobById(Guid id)
        {
            OperationResult<JobsGetDto?> op = new("GetJobById");
            try
            {
                var data = await _unitOfWork.GetAsync<Domain.Entities.Job.Jobs.Job>(x => x.Id == id , true);
                return data is null ? op.Failed("اطلاعات یافت نشد", HttpStatusCode.NotFound) : op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, _mapper.Map<JobsGetDto>(data));
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<object>> UpdateJob(Guid jobId ,UpdateJobDto job)
        {
            OperationResult<object> op = new("UpdateJob");
            try
            {
                var jobData = await _unitOfWork.GetAsync<Domain.Entities.Job.Jobs.Job>(x => x.Id == jobId, true);
                if (jobData is null)
                {
                    return op.Failed("اطلاعات جهت بروزرسانی یافت نشد", HttpStatusCode.NotFound);
                }
                var isJobSectionExist = await _unitOfWork.ExistsAsync<Domain.Entities.Job.JobSection.JobSection>(x => x.Id == job.JobSectionId);
                if (!isJobSectionExist)
                {
                    return op.Failed("نوع شغلی انتخاب شده اشتباه میباشد", HttpStatusCode.BadRequest);
                }
                var updateJob = await _unitOfWork.UpdateAsync<Domain.Entities.Job.Jobs.Job>(new Domain.Entities.Job.Jobs.Job
                {
                    Id = jobId,
                    Title = job.Title,
                    Description = job.Description,
                    Active = job.Active,
                    JobSectionId = job.JobSectionId,
                    Requirement = job.Requirement,
                    CreateDate = jobData.CreateDate,
                    ModifyDate = DateTime.Now,
                    UserId = jobData.UserId,
                });
                if (!updateJob)
                {
                    return op.Failed("خطا دربروزرسانی اطلاعات");
                }
                return op.Succeed("اطلاعات با موفقیت بروزرسانی شد");
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
    }
}