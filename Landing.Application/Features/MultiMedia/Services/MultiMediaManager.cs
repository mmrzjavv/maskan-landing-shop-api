using System.Net;
using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Application.Features.MultiMedia.DTOs;
using Landing.Domain.Entities.Multimedia;
using Landing.Domain.Interfaces.Repositories;

namespace Landing.Application.Features.MultiMedia.Services;
public class MultiMediaManager(IUnitOfWork unitOfWork, IMapper mapper) : IMultiMedia
{
    public async Task<OperationResult<bool>> CreateMultiMedia(MultiMediaDto.MultiMediaCommandDto create, Guid userId)
    {
        OperationResult<bool> op = new("MultiMedia");
        try
        {
            var createVideo = await unitOfWork.CreateAsync(new Multimedia
            {
                Description = create.Description,
                VideoName = create.Video,
                Thumbnail = create.Thumbnail,
                UserId = userId
            });
            return !createVideo
                ? op.Failed("خطا در ایجاد چند رسانه ای")
                : op.Succeed("چند رسانه ای با موفقیت ساخته شد");
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<MultiMediaDto.MultiMediaGetDto>> GetMultiMedia(int skip, int take)
    {
        OperationResult<MultiMediaDto.MultiMediaGetDto> op = new("MultiMedia");
        try
        {
            var data = await unitOfWork.GetPagedListAsync<Multimedia>(take, skip);
            return op.Succeed("اطلاعات با موفقیت دریافت شد", HttpStatusCode.OK,
                mapper.Map<List<MultiMediaDto.MultiMediaGetDto>>(data), data.Count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<bool>> DeleteMultiMedia(Guid id)
    {
        OperationResult<bool> op = new("MultiMedia");
        try
        {
            var data = await unitOfWork.GetAsync<Multimedia>(x => x.Id == id, true);
            if (data is null)
            {
                return op.Failed("اطلاعات جهت حذف یافت نشد", HttpStatusCode.NotFound);
            }
            var delete = await unitOfWork.DeleteAsync<Multimedia>(id);
            return !delete
                ? op.Failed("خطا در حذف اطلاعات")
                : op.Succeed("اطلاعات با موفقیت حذف شد");
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<bool>> UpdateMultiMedia(Guid id, MultiMediaDto.MultiMediaCommandDto update)
    {
        OperationResult<bool> op = new("MultiMedia");
        try
        {
            var data = await unitOfWork.GetAsync<Multimedia>(x => x.Id == id, true);
            if (data is null)
            {
                return op.Failed("اطلاعات جهت بروزرسانی یافت نشد", HttpStatusCode.NotFound);
            }
            var updateVideo = await unitOfWork.UpdateAsync(new Multimedia
            {
                Id = id,
                Description = update.Description,
                VideoName = update.Video,
                Thumbnail = update.Thumbnail,
                UserId = data.UserId,
                CreateDate = data.CreateDate,
                ModifyDate = DateTime.Now
            });
            return !updateVideo
                ? op.Failed("خطا در بروزرسانی چند رسانه ای")
                : op.Succeed("چند رسانه ای با موفقیت بروزرسانی شد");
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<MultiMediaDto.MultiMediaGetDto>> MultiMediaSearch(MultiMediaDto.MultiMediaSearchDto multiMediaSearchDto, string? include, int skip, int take)
    {
        OperationResult<MultiMediaDto.MultiMediaGetDto> op = new("MultiMediaSearch");
        try
        {
            var result = await unitOfWork.GetPagedListAsync<Multimedia>(take, skip);
            if (!string.IsNullOrEmpty(multiMediaSearchDto.Description))
            {
                result = result.Where(x => x.Description.Contains(multiMediaSearchDto.Description, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK,
                mapper.Map<List<MultiMediaDto.MultiMediaGetDto>>(result), result.Count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<int>> MultiMediaSearchCount(MultiMediaDto.MultiMediaSearchDto multiMediaSearchDto, string? include)
    {
        OperationResult<int> op = new("MultiMediaSearchCount");
        try
        {
            var result = await unitOfWork.GetAllAsync<Multimedia>();
            if (!string.IsNullOrEmpty(multiMediaSearchDto.Description))
            {
                result = result.Where(x => x.Description.Contains(multiMediaSearchDto.Description, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            return op.Succeed("تعداد با موفقیت محاسبه شد", HttpStatusCode.OK, result.Count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<MultiMediaDto.MultiMediaGetDto?>> GetMultiMediaById(Guid id)
    {
        OperationResult<MultiMediaDto.MultiMediaGetDto?> op = new("GetGuideById");
        try
        {
            var data = await unitOfWork.GetAsync<Multimedia>(x => x.Id == id, true);
            return data is null
                ? op.Failed("اطلاعات یافت نشد", HttpStatusCode.NotFound)
                : op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK,
                    mapper.Map<MultiMediaDto.MultiMediaGetDto>(data));
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
}