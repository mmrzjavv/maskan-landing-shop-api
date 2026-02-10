using System.Net;
using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Application.Features.JobRequest.DTOs;
using Landing.Application.Features.Attachment;
using Landing.Application.Features.Attachment.DTOs;
using Landing.Domain.Interfaces.Repositories;
using Landing.Domain.Interfaces.Services;

namespace Landing.Application.Features.JobRequest.Services
{
    public class JobRequestManager : IJobRequest
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IGenericSearchService _genericSearchService;
        private readonly IAttachment _attachmentService;
        public JobRequestManager(IUnitOfWork unitOfWork, IMapper mapper, IGenericSearchService genericSearchService,
            IAttachment attachmentService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _genericSearchService = genericSearchService;
            _attachmentService = attachmentService;
        }
        public async Task<OperationResult<object>> CreateJobRequest(JobRequestDto.CreateJobRequestDto create)
        {
            OperationResult<object> op = new("CreateJobRequest");
            try
            {
                if (create.JobId != null)
                {
                    var job = await _unitOfWork.GetAsync<Domain.Entities.Job.Jobs.Job>(x => x.Id == create.JobId, true);
                    if (job is null)
                    {
                        return op.Failed("شغل انتخاب شده نا معتبر میباشد", HttpStatusCode.BadRequest);
                    }
                }
                var attachmentDto = new AttachmentDto(create.ApplicantResume);
                var uploadResult = await _attachmentService.Upload(attachmentDto, AttachmentType.Pdf);
                if (uploadResult.Status != HttpStatusCode.OK || uploadResult.Object == null)
                {
                    return op.Failed($"Failed to upload PDF: {uploadResult.Message}", uploadResult.Status);
                }
                var fileName = ((dynamic)uploadResult.Object).FileName?.ToString();
                if (string.IsNullOrEmpty(fileName))
                {
                    return op.Failed("Failed to get uploaded file name", HttpStatusCode.InternalServerError);
                }
                var createJobRequest = await _unitOfWork.CreateAsync<Domain.Entities.Job.JobRequest.JobRequest>(
                    new Domain.Entities.Job.JobRequest.JobRequest
                    {
                        ApplicantFullName = create.ApplicantFullName,
                        ApplicantMobileNumber = create.ApplicantMobileNumber,
                        ApplicantDescription = create.ApplicantDescription,
                        ApplicantMail = create.ApplicantMail,
                        ApplicantResume = fileName,
                        JobId = create.JobId,
                        State = (int)JobRequestState.AwaitingReview,
                    });
                return !createJobRequest
                    ? op.Failed("خطا در ثبت اطلاعات")
                    : op.Succeed("اطلاعات با موفقیت ثبت شد");
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<JobRequestDto.JobRequestGetDto>> JobRequestSearch(JobRequestDto.JobRequestSearchDto search, string? include, int skip, int take)
        {
            var op = new OperationResult<JobRequestDto.JobRequestGetDto>("JobRequestSearch");
            try
            {
                var searchTerms = _genericSearchService.CreateDictionaryFromDto(search);
                var result = await _genericSearchService.SearchAsync<Domain.Entities.Job.JobRequest.JobRequest>(
                    searchTerms, include, true, skip, take);
                var mappedResult = _mapper.Map<List<JobRequestDto.JobRequestGetDto>>(result);
                return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, mappedResult, result.Count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در جستجو", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<int>> JobRequestSearchCount(JobRequestDto.JobRequestSearchDto jobRequestSearchDto, string? include)
        {
            var op = new OperationResult<int>("JobRequestSearchCount");
            try
            {
                var searchTerms = _genericSearchService.CreateDictionaryFromDto(jobRequestSearchDto);
                var count = await _genericSearchService.CountAsync<Domain.Entities.Job.JobRequest.JobRequest>(searchTerms, include);
                return op.Succeed("تعداد با موفقیت محاسبه شد", HttpStatusCode.OK, count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در محاسبه تعداد", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<JobRequestDto.JobRequestGetDto>> GetJobRequests(int take, int skip)
        {
            OperationResult<JobRequestDto.JobRequestGetDto> op = new("GetJobRequests");
            try
            {
                if (take <= 0 || skip < 0)
                {
                    return op.Failed("تنظیمات صفحه بندی به اشتباه انجام شده", HttpStatusCode.BadRequest);
                }
                var jobRequestData = await _unitOfWork.GetJoinedPagedListAsync<Domain.Entities.Job.JobRequest.JobRequest>(
                    take,
                    skip,
                    includeNavigationProperty: jr => jr.Job);
                return
                    op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK,
                        _mapper.Map<List<JobRequestDto.JobRequestGetDto>>(jobRequestData), jobRequestData.Count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public Task<OperationResult<EnumValueDto>> GetJobRequestState()
        {
            OperationResult<EnumValueDto> op = new("GetJobRequestState");
            var enumValues = Enum.GetValues(typeof(JobRequestState))
                .Cast<JobRequestState>()
                .Select(e => new EnumValueDto { Value = (int)e, Name = e.ToString() })
                .ToList();
            return Task.FromResult(op.Succeed("اطلاعات با موفقیت دریافت شد", HttpStatusCode.OK,
                enumValues));
        }
        public async Task<OperationResult<JobRequestDto.JobRequestGetDto?>> GetJobRequestById(Guid id)
        {
            OperationResult<JobRequestDto.JobRequestGetDto?> op = new("GetGuideById");
            try
            {
                var data = await _unitOfWork.GetAsync<Domain.Entities.FaqType.FaqType>(x => x.Id == id, true);
                return
                    op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK,
                        _mapper.Map<JobRequestDto.JobRequestGetDto>(data));
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<object>> UpdateJobRequestState(Guid jobRequestId, int state)
        {
            OperationResult<object> op = new("UpdateJobRequestState");
            try
            {
                var data = await _unitOfWork.GetAsync<Domain.Entities.Job.JobRequest.JobRequest>(x => x.Id == jobRequestId, true);
                if (data == null)
                {
                    return op.Failed("اطلاعات جهت بروزرسانی وجود ندارد", HttpStatusCode.NotFound);
                }
                var isStateExists = Enum.IsDefined(typeof(JobRequestState), state);
                if (!isStateExists)
                {
                    return op.Failed("وضعیت انتخاب شده معتبر نمیباشد ", HttpStatusCode.BadRequest);
                }
                var updateJobRequest = await _unitOfWork.UpdateAsync<Domain.Entities.Job.JobRequest.JobRequest>(
                    new Domain.Entities.Job.JobRequest.JobRequest
                    {
                        Id = jobRequestId,
                        ApplicantFullName = data.ApplicantFullName,
                        ApplicantDescription = data.ApplicantDescription,
                        ApplicantMail = data.ApplicantMail,
                        ApplicantMobileNumber = data.ApplicantMobileNumber,
                        ApplicantResume = data.ApplicantResume,
                        JobId = data.JobId,
                        State = state
                    });
                if (!updateJobRequest)
                {
                    return op.Failed("خطا در بروزرسانی ");
                }
                return op.Succeed("اطلاعات با موفقیت بروزرسانی شد");
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        private enum JobRequestState
        {
            AwaitingReview = 1,
            UnderReview = 2,
            Confirmed = 3,
            Rejected = 4
        }
    }
}