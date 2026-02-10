using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Domain.Interfaces.Repositories;
using Landing.Domain.Interfaces.Services;
using static Landing.Application.Features.JobSection.DTOs.JobSectionDto;
namespace Landing.Application.Features.JobSection.Services
{
    public class JobSectionManager : IJobSection
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IGenericSearchService _genericSearchService;
        public JobSectionManager(IUnitOfWork unitOfWork, IMapper mapper, IGenericSearchService genericSearchService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _genericSearchService = genericSearchService;
        }
        public async Task<OperationResult<object>> CreateJobSection(JobSectionCreateDto jobSection)
        {
            OperationResult<object> op = new("CreateJobSection");
            try
            {
                var createJobSection =
                    await _unitOfWork.CreateAsync<Domain.Entities.Job.JobSection.JobSection>(
                        _mapper.Map<Domain.Entities.Job.JobSection.JobSection>(jobSection));
                if (!createJobSection)
                {
                    return op.Failed("خطا در ثبت اطلاعات");
                }
                return op.Succeed("اطلاعات با موفقیت ثبت شد");
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, System.Net.HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<object>> DeleteJobSection(Guid jobSectionId)
        {
            OperationResult<object> op = new("DeleteJobSection");
            try
            {
                var isJobSectionExist =
                    await _unitOfWork.ExistsAsync<Domain.Entities.Job.JobSection.JobSection>(x => x.Id == jobSectionId);
                if (!isJobSectionExist)
                {
                    return op.Failed("اطلاعات جهت حذف یافت نشد", System.Net.HttpStatusCode.NotFound);
                }
                var isJobWithThisSection =
                    await _unitOfWork.ExistsAsync<Domain.Entities.Job.Jobs.Job>(x => x.JobSectionId == jobSectionId);
                if (isJobWithThisSection)
                {
                    return op.Failed("شغل هایی با این بخش شغل وجود دارند لذا حذف ممکن نیست",
                        System.Net.HttpStatusCode.BadRequest);
                }
                var deleteJobSection = await _unitOfWork.DeleteAsync<Domain.Entities.Job.JobSection.JobSection>(jobSectionId);
                if (!deleteJobSection)
                {
                    return op.Failed("خطا در ثبت اطلاعات");
                }
                return op.Succeed("اطلاعات با موفقیت حذف شد");
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, System.Net.HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<JobSectionGetDto>> GetJobSections(int skip , int take)
        {
            OperationResult<JobSectionGetDto> op = new("GetJobSections");
            try
            {
                var jobSections = await _unitOfWork.GetPagedListAsync<Domain.Entities.Job.JobSection.JobSection>(take , skip);
                if (jobSections.Count == 0)
                {
                    return op.Failed("اطلاعات یافت نشد", System.Net.HttpStatusCode.OK);
                }
                return op.Succeed("اطلاعات باموفقیت یافت شد", System.Net.HttpStatusCode.OK,
                    _mapper.Map<List<JobSectionGetDto>>(jobSections), jobSections.Count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, System.Net.HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<JobSectionGetDto>> JobSectionSearch(JobSectionSearchDto search, string? include, int skip, int take)
        {
            var op = new OperationResult<JobSectionGetDto>("JobSectionSearch");
            try
            {
                var searchTerms = _genericSearchService.CreateDictionaryFromDto(search);
                var result = await _genericSearchService.SearchAsync<Domain.Entities.Job.JobSection.JobSection>(
                    searchTerms, include, true, skip, take);
                var mappedResult = _mapper.Map<List<JobSectionGetDto>>(result);
                return op.Succeed("اطلاعات با موفقیت یافت شد", System.Net.HttpStatusCode.OK, mappedResult, result.Count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در جستجو", ex.Message, System.Net.HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<int>> JobSectionSearchCount(JobSectionSearchDto jobSectionSearchDto, string? include)
        {
            var op = new OperationResult<int>("JobSectionSearchCount");
            try
            {
                var searchTerms = _genericSearchService.CreateDictionaryFromDto(jobSectionSearchDto);
                var count = await _genericSearchService.CountAsync<Domain.Entities.Job.JobSection.JobSection>(searchTerms, include);
                return op.Succeed("تعداد با موفقیت محاسبه شد", System.Net.HttpStatusCode.OK, count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در محاسبه تعداد", ex.Message, System.Net.HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<object>> UpdateJobSection(Guid jobSectionId,
            JobSectionUpdateDto jobSection)
        {
            OperationResult<object> op = new("UpdateJobSection");
            try
            {
                var isJobSectionExist =
                    await _unitOfWork.ExistsAsync<Domain.Entities.Job.JobSection.JobSection>(x => x.Id == jobSectionId);
                if (!isJobSectionExist)
                {
                    return op.Failed("اطلاعات جهت بروزرسانی یافت نشد", System.Net.HttpStatusCode.NotFound);
                }
                var updateJobSection = await _unitOfWork.UpdateAsync<Domain.Entities.Job.JobSection.JobSection>(
                    new Domain.Entities.Job.JobSection.JobSection
                    {
                        Id = jobSectionId,
                        Name = jobSection.JobSectionName,
                    });
                if (!updateJobSection)
                {
                    return op.Failed("خطا در ثبت اطلاعات");
                }
                return op.Succeed("اطلاعات با موفقیت ثبت شد");
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, System.Net.HttpStatusCode.InternalServerError);
            }
        }
    }
}