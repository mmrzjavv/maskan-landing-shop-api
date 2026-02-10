using System.Net;
using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Domain.Interfaces.Repositories;
using Landing.Domain.Interfaces.Services;
using static Landing.Application.Features.FaqType.DTOs.FaqTypeDto;
namespace Landing.Application.Features.FaqType.Services
{
    public class FaqTypeManager : IFaqType
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericSearchService _genericSearchService;
        public FaqTypeManager(IUnitOfWork unitOfWork, IMapper mapper, IGenericSearchService genericSearchService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _genericSearchService = genericSearchService;
        }
        public async Task<OperationResult<object>> CreateFaqType(FaqTypeCreateReq faqType)
        {
            OperationResult<object> op = new("CreateFaqType");
            try
            {
                var createFaqType = await _unitOfWork.CreateAsync(new Domain.Entities.FaqType.FaqType
                {
                    DisplayName = faqType.DisplayName,
                });
                if (!createFaqType)
                    return op.Failed("خطا در طی ثبت اطلاعات", HttpStatusCode.BadRequest);
                return op.Succeed("اطلاعات با موفقیت ثبت شد");
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<object>> DeleteFaqTypes(Guid faqTypeId)
        {
            OperationResult<object> op = new("DeleteType");
            try
            {
                var data = await _unitOfWork.GetAsync<Domain.Entities.FaqType.FaqType>(x => x.Id == faqTypeId, true);
                if (data == null)
                    return op.Failed("اطلاعات جهت حذف در سامانه وجود ندارد", HttpStatusCode.NotFound);
                var isFaqExist = await _unitOfWork.ExistsAsync<Domain.Entities.Faq.Faq>(x => x.FaqTypeId == faqTypeId);
                if (isFaqExist)
                {
                    return op.Failed("سوال متداولی با این نوع سوال متداول وجود دارد لذا حذف نوع سوال متداول ممکن نیست",
                        HttpStatusCode.BadRequest);
                }
                var deleteFaqType = await _unitOfWork.DeleteAsync<Domain.Entities.FaqType.FaqType>(faqTypeId);
                if (!deleteFaqType)
                    return op.Failed("خطا در طی حذف اطلاعات");
                return op.Succeed("اطلاعات با موفقیت حذف شد");
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<FaqTypeGetRes>> FaqTypeSearch(FaqTypeSearchDto search, string? include, int skip, int take)
        {
            var op = new OperationResult<FaqTypeGetRes>("FaqTypeSearch");
            try
            {
                var searchTerms = _genericSearchService.CreateDictionaryFromDto(search);
                var result = await _genericSearchService.SearchAsync<Domain.Entities.FaqType.FaqType>(
                    searchTerms, include, true, skip, take);
                var mappedResult = _mapper.Map<List<FaqTypeGetRes>>(result);
                return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, mappedResult, result.Count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در جستجو", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<int>> FaqTypeSearchCount(FaqTypeSearchDto faqTypeSearchDto, string? include)
        {
            var op = new OperationResult<int>("FaqTypeSearchCount");
            try
            {
                var searchTerms = _genericSearchService.CreateDictionaryFromDto(faqTypeSearchDto);
                var count = await _genericSearchService.CountAsync<Domain.Entities.FaqType.FaqType>(searchTerms, include);
                return op.Succeed("تعداد با موفقیت محاسبه شد", HttpStatusCode.OK, count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در محاسبه تعداد", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<FaqTypeGetRes>> GetFaqTypes(Guid? faqTypeId, int take, int skip)
        {
            OperationResult<FaqTypeGetRes> op = new("GetFaqType");
            try
            {
                var data = await _unitOfWork.GetPagedListAsync<Domain.Entities.FaqType.FaqType>(take, skip);
                if (faqTypeId.HasValue)
                {
                    data = data.Where(x => x.Id == faqTypeId.Value).ToList();
                }
                if (data.Count == 0)
                    return op.Failed("اطلاعات یافت نشد", HttpStatusCode.OK);
                return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK,
                    _mapper.Map<List<FaqTypeGetRes>>(data), data.Count);
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<FaqTypeGetRes?>> GetFaqTypeById(Guid id)
        {
            OperationResult<FaqTypeGetRes?> op = new("GetFaqTypeById");
            try
            {
                var data = await _unitOfWork.GetAsync<Domain.Entities.FaqType.FaqType>(x => x.Id == id, true);
                return data is null
                    ? op.Failed("اطلاعات یافت نشد", HttpStatusCode.NotFound)
                    : op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK,
                        _mapper.Map<FaqTypeGetRes>(data));
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
        public async Task<OperationResult<object>> UpdateFaqType(Guid faqTypeId, FaqTypeUpdateReq faqType)
        {
            OperationResult<object> op = new("UpdateFaqType");
            try
            {
                var data = await _unitOfWork.GetAsync<Domain.Entities.FaqType.FaqType>(x => x.Id == faqTypeId, true);
                if (data == null)
                    return op.Failed("اطلاعات جهت بروزرسانی در سامانه وجود ندارد", HttpStatusCode.NotFound);
                var updateFaqType = await _unitOfWork.UpdateAsync(new Domain.Entities.FaqType.FaqType
                {
                    Id = data.Id,
                    DisplayName = faqType.DisplayName,
                    CreateDate = data.CreateDate,
                    ModifyDate = DateTime.Now,
                });
                if (!updateFaqType)
                    return op.Failed("خطا در بروزرسانی اطلاعات");
                return op.Succeed("اطلاعات با موفقیت بروزرسانی شد");
            }
            catch (Exception ex)
            {
                return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
            }
        }
    }
}