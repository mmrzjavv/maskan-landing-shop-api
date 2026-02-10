using System.Net;
using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Domain.Interfaces.Repositories;
using Landing.Domain.Interfaces.Services;
using static Landing.Application.Features.Faq.DTOs.FaqDto;
namespace Landing.Application.Features.Faq.Services
{
    public class FaqManager : IFaq
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IGenericSearchService _genericSearchService;
        public FaqManager(IUnitOfWork unitOfWork, IMapper mapper, IGenericSearchService genericSearchService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _genericSearchService = genericSearchService;
        }
        public async Task<OperationResult<object>> CreateFaq(FaqCreateDto faqCreateDto, Guid userId)
        {
            OperationResult<object> op = new("CreateFaq");
            try
            {
                var checkFaqTypeExist =
                    await _unitOfWork.ExistsAsync<Domain.Entities.FaqType.FaqType>(x => x.Id == faqCreateDto.FaqTypeId);
                if (!checkFaqTypeExist)
                {
                    return op.Failed("نوع سوالات متداول انتخاب شده موجود نمی باشد ",
                        HttpStatusCode.BadRequest);
                }
                await _unitOfWork.CreateAsync(new Domain.Entities.Faq.Faq
                {
                    FaqTitle = faqCreateDto.FaqTitle,
                    FaqAnswer = faqCreateDto.FaqAnswer,
                    Active = faqCreateDto.Active,
                    FaqTypeId = faqCreateDto.FaqTypeId,
                    UserId = userId,
                });
                return op.Succeed("سوالات با موفقیت ایجاد شدند", HttpStatusCode.Created);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<object>> DeleteFaq(Guid faqId)
        {
            OperationResult<object> op = new("DeleteFaq");
            try
            {
                var isFaqExist = await _unitOfWork.ExistsAsync<Domain.Entities.Faq.Faq>(x => x.Id == faqId);
                if (!isFaqExist)
                {
                    return op.Failed("سوال متداول انتخاب شده یافت نشد", HttpStatusCode.BadRequest);
                }
                var success = await _unitOfWork.DeleteAsync<Domain.Entities.Faq.Faq>(faqId);
                if (!success)
                    return op.Failed("حذف سوال با خطا مواجه شد", HttpStatusCode.InternalServerError);
                return op.Succeed("سوال با موفقیت حذف شد");
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<FaqGetDto>> GetAllFaqs(int take, int skip, Guid? typeId)
        {
            OperationResult<FaqGetDto> op = new("GetAllFaqs");
            try
            {
                if (take <= 0 || skip < 0)
                {
                    return op.Failed("تنظیمات صفحه بندی به اشتباه انجام شده", HttpStatusCode.BadRequest);
                }
                var faqs = await _unitOfWork.GetPagedListAsync<Domain.Entities.Faq.Faq>(take, skip);
                if (faqs.Count == 0)
                    return op.Failed("هیچ سوالی یافت نشد", HttpStatusCode.OK);
                if (typeId.HasValue)
                {
                    faqs = faqs.Where(x => x.FaqTypeId == typeId).ToList();
                }
                return op.Succeed("عملیات با موفقیت انجام شد", HttpStatusCode.OK, _mapper.Map<List<FaqGetDto>>(faqs));
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<FaqGetDto?>> GetFaqById(Guid faqId)
        {
            OperationResult<FaqGetDto?> op = new("GetFaqById");
            try
            {
                var faq = await _unitOfWork.GetAsync<Domain.Entities.Faq.Faq>(x => x.Id == faqId, true);
                if (faq == null)
                    return op.Failed("سوال یافت نشد", HttpStatusCode.NotFound);
                var faqDto = _mapper.Map<FaqGetDto>(faq);
                return op.Succeed("موفقیت‌آمیز", HttpStatusCode.OK, faqDto);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<FaqGetDto>> GetFaqsByTypeId(Guid faqTypeId)
        {
            OperationResult<FaqGetDto> op = new("GetFaqsByTypeId");
            try
            {
                var faqs = await _unitOfWork.GetAllAsync<Domain.Entities.Faq.Faq>(
                    includes: null,
                    orderBy: "Id",
                    orderByDescending: true,
                    disableTracking: true);
                if (faqs.Count == 0)
                    return op.Failed("هیچ سوالی یافت نشد", HttpStatusCode.NotFound);
                var filteredFaqs = faqs
                    .Where(f => f.FaqTypeId == faqTypeId)
                    .ToList();
                if (filteredFaqs.Count == 0)
                    return op.Failed("هیچ سوالی برای این نوع یافت نشد", HttpStatusCode.NotFound);
                var faqDtos = _mapper.Map<List<FaqGetDto>>(filteredFaqs);
                return op.Succeed("سوالات مربوط به نوع با موفقیت یافت شد", HttpStatusCode.OK, faqDtos);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<FaqGetDto>> FaqSearch(FaqSearchDto search, string? include, int skip, int take)
        {
            var op = new OperationResult<FaqGetDto>("FaqSearch");
            try
            {
                var searchTerms = _genericSearchService.CreateDictionaryFromDto(search);
                var result = await _genericSearchService.SearchAsync<Domain.Entities.Faq.Faq>(
                    searchTerms, include, true, skip, take);
                var mappedResult = _mapper.Map<List<FaqGetDto>>(result);
                return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, mappedResult, result.Count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در جستجو", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<int>> FaqSearchCount(FaqSearchDto faqSearchDto, string? include)
        {
            var op = new OperationResult<int>("FaqSearchCount");
            try
            {
                var searchTerms = _genericSearchService.CreateDictionaryFromDto(faqSearchDto);
                var count = await _genericSearchService.CountAsync<Domain.Entities.Faq.Faq>(searchTerms, include);
                return op.Succeed("تعداد با موفقیت محاسبه شد", HttpStatusCode.OK, count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در محاسبه تعداد", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<FaqGetDto>> SearchFaqs(string searchTerm)
        {
            OperationResult<FaqGetDto> op = new("SearchFaqs");
            try
            {
                var faqs = await _unitOfWork.GetAllAsync<Domain.Entities.Faq.Faq>(
                    includes: null,
                    orderBy: "Id",
                    orderByDescending: true,
                    disableTracking: true);
                if (faqs.Count == 0)
                    return op.Failed("هیچ سوالی یافت نشد", HttpStatusCode.NotFound);
                var filteredFaqs = faqs
                    .Where(f => f.FaqTitle.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                f.FaqAnswer.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                if (filteredFaqs.Count == 0)
                    return op.Failed("هیچ سوالی مطابق جستجو یافت نشد", HttpStatusCode.OK);
                var faqList = _mapper.Map<List<FaqGetDto>>(filteredFaqs);
                return op.Succeed("جستجو موفقیت‌آمیز بود", HttpStatusCode.OK, faqList , faqList.Count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<object>> UpdateFaq(Guid faqId, FaqUpdateDto faqUpdateDto)
        {
            OperationResult<object> op = new("UpdateFaq");
            try
            {
                var faq = await _unitOfWork.GetAsync<Domain.Entities.Faq.Faq>(x => x.Id == faqId, true);
                if (faq == null)
                {
                    return op.Failed("سوال یافت نشد", HttpStatusCode.NotFound);
                }
                var faqTypeExist =
                    await _unitOfWork.ExistsAsync<Domain.Entities.FaqType.FaqType>(x => x.Id == faqUpdateDto.FaqTypeId);
                if (!faqTypeExist)
                {
                    return op.Failed("نوع سوالات متداول انتخاب شده معتبر نمی باشد", HttpStatusCode.BadRequest);
                }
                var updateFaq = await _unitOfWork.UpdateAsync(new Domain.Entities.Faq.Faq
                {
                    Id = faqId,
                    FaqTitle = faqUpdateDto.FaqTitle,
                    FaqAnswer = faqUpdateDto.FaqAnswer,
                    FaqType = faq.FaqType,
                    Active = faqUpdateDto.Active,
                    FaqTypeId = faqUpdateDto.FaqTypeId,
                    UserId = faq.UserId,
                    ModifyDate = DateTime.Now,
                });
                if (!updateFaq)
                    return op.Failed("بروزرسانی سوال با خطا مواجه شد", HttpStatusCode.InternalServerError);
                return op.Succeed("سوال با موفقیت بروزرسانی شد");
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
    }
}