using System.Net;
using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Application.Features.Review.DTOs;
using Landing.Domain.Entities.Review;
using Landing.Domain.Interfaces.Repositories;
using Landing.Domain.Interfaces.Services;

namespace Landing.Application.Features.Review.Services;
public class ReviewManager(IUnitOfWork unitOfWork, IMapper mapper, IGenericSearchService genericSearchService) : IReview
{
    public async Task<OperationResult<object>> CreateReview(ReviewDto.ReviewCreateDto reviewCreateDto)
    {
        OperationResult<object> op = new("CreateReview");
        try
        {
            var isRateValid = reviewCreateDto.Rate is > 0 and < 6;
            if (!isRateValid)
            {
                return op.Failed("ارزیابی معتبر نیست ", HttpStatusCode.BadRequest);
            }
            await unitOfWork.CreateAsync<Reviews>
                (mapper.Map<Reviews>(reviewCreateDto));
            return op.Succeed("نظر شما ثبت شد");
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<object>> UpdateAnswer(Guid id, ReviewDto.ReviewUpdateDto reviewUpdateDto)
    {
        OperationResult<object> op = new("UpdateAnswer");
        try
        {
            var isExist = await unitOfWork.ExistsAsync<Reviews>(x => x.Id == id);
            if (!isExist)
            {
                return op.Failed("اطلاعات یافت نشد ", HttpStatusCode.NotFound);
            }
            var data = await unitOfWork.GetAsync<Reviews>(
                x => x.Id == id, true);
            if (data is null)
            {
                return op.Failed("اطلاعات یافت نشد ", HttpStatusCode.NotFound);
            }
            if (data.IsAccept == false)
            {
                return op.Failed("نظر هنوز تایید نشده است ابتدا نظر باید تایید شود", HttpStatusCode.BadRequest);
            }
            data.Answer = reviewUpdateDto.Answer;
            data.ModifyDate = DateTime.Now;
            await unitOfWork.UpdateAsync<Reviews>(data);
            return op.Succeed("اطلاعات با موفقیت بروزرسانی شد");
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<ReviewDto.ReviewGetDto>> GetReview(int take, int skip, bool? approved)
    {
        OperationResult<ReviewDto.ReviewGetDto> op = new("GetReview");
        try
        {
            var data = await unitOfWork.GetPagedListAsync<Reviews>(take, skip);
            if (approved is null)
            {
                return op.Succeed("اطلاعات با موفقیت دریافت شد", HttpStatusCode.OK,
                    mapper.Map<List<ReviewDto.ReviewGetDto>>(data));
            }
            data = approved == true ? data.Where(x => x.IsAccept).ToList() : data.Where(x => x.IsAccept == false).ToList();
            return op.Succeed("اطلاعات با موفقیت دریافت شد", HttpStatusCode.OK,
                mapper.Map<List<ReviewDto.ReviewGetDto>>(data), data.Count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<ReviewDto.ReviewGetDto>> GetAllReviews(ReviewDto.ReviewSearchDto searchDto, string? include,
        int skip, int take)
    {
        OperationResult<ReviewDto.ReviewGetDto> op = new("GetAllReviews");
        try
        {
            var searchTerms = genericSearchService.CreateDictionaryFromDto(searchDto);
            var result =
                await genericSearchService.SearchAsync<Reviews>(searchTerms,
                    include, true, skip, take);
            return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, mapper.Map<List<ReviewDto.ReviewGetDto>>(result));
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<ReviewDto.ReviewGetDto?>> GetReviewById(Guid id)
    {
        OperationResult<ReviewDto.ReviewGetDto?> op = new("GetReviewById");
        try
        {
            var data = await unitOfWork.GetAsync<Reviews>(x => x.Id == id , true );
            return data is null ? op.Failed("خطا در طی عملیات", HttpStatusCode.NotFound) : op.Succeed("اطلاعات با موفقیت یافت شد" , HttpStatusCode.OK, mapper.Map<ReviewDto.ReviewGetDto>(data));
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<object>> UpdateConfirmation(Guid id)
    {
        OperationResult<object> op = new("UpdateConfirmation");
        try
        {
            var isExist = await unitOfWork.ExistsAsync<Reviews>(x => x.Id == id);
            if (!isExist)
            {
                return op.Failed("اطلاعات جهت بروزرسانی یافت نشد", HttpStatusCode.NotFound);
            }
            var data = await unitOfWork.GetAsync<Reviews>(x => x.Id == id, true);
            if (data == null)
            {
               return op.Failed("اطلاعات جهت بروزرسانی یافت نشد", HttpStatusCode.NotFound);
            }
            data.IsAccept = !data.IsAccept;
            await unitOfWork.UpdateAsync(data);
            return op.Succeed("اطلاعات با موفقیت بروزسانی شد");
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<ReviewDto.ReviewGetDto>> ReviewSearch(ReviewDto.ReviewSearchDto search, string? include, int skip, int take)
    {
        var op = new OperationResult<ReviewDto.ReviewGetDto>("ReviewSearch");
        try
        {
            var searchTerms = genericSearchService.CreateDictionaryFromDto(search);
            var result = await genericSearchService.SearchAsync<Reviews>(
                searchTerms, include, true, skip, take);
            var mappedResult = mapper.Map<List<ReviewDto.ReviewGetDto>>(result);
            return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, mappedResult, result.Count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در جستجو", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<int>> ReviewSearchCount(ReviewDto.ReviewSearchDto reviewSearchDto, string? include)
    {
        var op = new OperationResult<int>("ReviewSearchCount");
        try
        {
            var searchTerms = genericSearchService.CreateDictionaryFromDto(reviewSearchDto);
            var count = await genericSearchService.CountAsync<Reviews>(searchTerms, include);
            return op.Succeed("تعداد با موفقیت محاسبه شد", HttpStatusCode.OK, count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در محاسبه تعداد", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
}