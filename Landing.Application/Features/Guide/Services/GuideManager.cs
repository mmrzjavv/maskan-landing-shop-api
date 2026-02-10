using System.Net;
using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Application.Features.Guide.DTOs;
using Landing.Domain.Interfaces.Repositories;

namespace Landing.Application.Features.Guide.Services;
public class GuideManager(IUnitOfWork unitOfWork, IMapper mapper) : IGuide
{
    public async Task<OperationResult<bool>> CreateGuide(GuideDto.GuideCommandDto create, Guid userId)
    {
        OperationResult<bool> op = new("Guid");
        try
        {
            var createVideo = await unitOfWork.CreateAsync(new Domain.Entities.Guide.Guide
            {
                Title = create.Title,
                FileName = create.File,
                UserId = userId
            });
            return !createVideo
                ? op.Failed("خطا در ایجاد راهنما")
                : op.Succeed("راهنما با موفقیت ساخته شد");
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<GuideDto.GuideGetDto>> GetGuides(int skip, int take)
    {
        OperationResult<GuideDto.GuideGetDto> op = new("Guid");
        try
        {
            var data = await unitOfWork.GetPagedListAsync<Domain.Entities.Guide.Guide>(take, skip);
            return op.Succeed("اطلاعات با موفقیت دریافت شد", HttpStatusCode.OK,
                mapper.Map<List<GuideDto.GuideGetDto>>(data), data.Count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<GuideDto.GuideGetDto?>> GetGuideById(Guid id)
    {
        OperationResult<GuideDto.GuideGetDto?> op = new("GetGuideById");
        try
        {
            var data = await unitOfWork.GetAsync<Domain.Entities.Guide.Guide>(x => x.Id == id, true);
            return data is null
                ? op.Failed("اطلاعات یافت شد", HttpStatusCode.OK)
                : op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, mapper.Map<GuideDto.GuideGetDto>(data));
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<bool>> DeleteGuide(Guid id)
    {
        OperationResult<bool> op = new("Guid");
        try
        {
            var data = await unitOfWork.GetAsync<Domain.Entities.Guide.Guide>(x => x.Id == id, true);
            if (data is null)
            {
                return op.Failed("اطلاعات یافت نشد", HttpStatusCode.NotFound);
            }
            var delete = await unitOfWork.DeleteAsync<Domain.Entities.Guide.Guide>(id);
            return !delete
                ? op.Failed("خطا در حذف اطلاعات")
                : op.Succeed("اطلاعات با موفقیت حذف شد");
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<bool>> UpdateGuide(Guid id, GuideDto.GuideCommandDto update)
    {
        OperationResult<bool> op = new("Guid");
        try
        {
            var data = await unitOfWork.GetAsync<Domain.Entities.Guide.Guide>(x => x.Id == id, true);
            if (data is null)
            {
                return op.Failed("اطلاعات جهت بروزرسانی یافت نشد", HttpStatusCode.NotFound);
            }
            var updateVideo = await unitOfWork.UpdateAsync(new Domain.Entities.Guide.Guide
            {
                Id = id,
                Title = update.Title,
                FileName = update.File,
                UserId = data.UserId,
                CreateDate = data.CreateDate,
                ModifyDate = DateTime.Now
            });
            return !updateVideo
                ? op.Failed("خطا در بروزرسانی راهنما")
                : op.Succeed("راهنما با موفقیت بروزرسانی شد");
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<GuideDto.GuideGetDto>> GuideSearch(GuideDto.GuideSearchDto guideSearchDto, string? include, int skip, int take)
    {
        OperationResult<GuideDto.GuideGetDto> op = new("GuideSearch");
        try
        {
            var searchTerms = new Dictionary<string, string>();
            if (!string.IsNullOrEmpty(guideSearchDto.Title))
            {
                searchTerms.Add("Title", guideSearchDto.Title);
            }
            var result = await unitOfWork.GetPagedListAsync<Domain.Entities.Guide.Guide>(take, skip);
            if (!string.IsNullOrEmpty(guideSearchDto.Title))
            {
                result = result.Where(x => x.Title.Contains(guideSearchDto.Title, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK,
                mapper.Map<List<GuideDto.GuideGetDto>>(result), result.Count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<int>> GuideSearchCount(GuideDto.GuideSearchDto guideSearchDto, string? include)
    {
        OperationResult<int> op = new("GuideSearchCount");
        try
        {
            var result = await unitOfWork.GetAllAsync<Domain.Entities.Guide.Guide>();
            if (!string.IsNullOrEmpty(guideSearchDto.Title))
            {
                result = result.Where(x => x.Title.Contains(guideSearchDto.Title, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            return op.Succeed("تعداد با موفقیت محاسبه شد", HttpStatusCode.OK, result.Count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
}