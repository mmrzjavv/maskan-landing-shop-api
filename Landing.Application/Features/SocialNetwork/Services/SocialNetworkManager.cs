using System.Net;
using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Application.Features.SocialNetwork.DTOs;
using Landing.Domain.Interfaces.Repositories;
using Landing.Domain.Interfaces.Services;

namespace Landing.Application.Features.SocialNetwork.Services;
public class SocialNetworkManager(IUnitOfWork unitOfWork, IMapper mapper, IGenericSearchService genericSearchService)
    : ISocialNetwork
{
    public async Task<OperationResult<SocialNetworkDto.SocialNetworkGetDto>> GetSocialNetworksAsync(int take, int skip)
    {
        OperationResult<SocialNetworkDto.SocialNetworkGetDto> op =
            new("GetSocialNetworksAsync");
        try
        {
            var data = await unitOfWork.GetPagedListAsync<Domain.Entities.SocialNetwork.SocialNetwork>(take, skip);
            if (data is { Count: 0 })
            {
                return op.Failed("اطلاعات یافت نشد", HttpStatusCode.OK);
            }
            return op.Succeed(
                "اطلاعات با موفقیت یافت شد",
                HttpStatusCode.OK,
                mapper.Map<List<SocialNetworkDto.SocialNetworkGetDto>>
                (data.OrderBy(x => x.Order).ToList()
                ),data.Count
            );
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<SocialNetworkDto.SocialNetworkGetDto>> SocialNetworkSearch(
        SocialNetworkDto.SocialNetworkSearchDto search, string? include, int skip, int take, bool orderByDescending,
        string? orderByProperty)
    {
        var op = new OperationResult<SocialNetworkDto.SocialNetworkGetDto>("SocialNetworkSearch");
        try
        {
            var searchTerms = genericSearchService.CreateDictionaryFromDto(search);
            var result = await genericSearchService.SearchAsync<Domain.Entities.SocialNetwork.SocialNetwork>(
                searchTerms, include, true, skip, take);
            var mappedResult = mapper.Map<List<SocialNetworkDto.SocialNetworkGetDto>>(result);
            return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, mappedResult, result.Count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در جستجو", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<int>> SocialNetworkSearchCount(SocialNetworkDto.SocialNetworkSearchDto socialNetworkSearchDto, string? include)
    {
        var op = new OperationResult<int>("SocialNetworkSearchCount");
        try
        {
            var searchTerms = genericSearchService.CreateDictionaryFromDto(socialNetworkSearchDto);
            var count = await genericSearchService.CountAsync<Domain.Entities.SocialNetwork.SocialNetwork>(searchTerms, include, true, null, null);
            return op.Succeed("تعداد با موفقیت محاسبه شد", HttpStatusCode.OK, count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در محاسبه تعداد", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<object>> CreateSocialNetwork(
        SocialNetworkDto.SocialNetworkCreateDto createSocialNetwork)
    {
        OperationResult<object> op = new("CreateSocialNetwork");
        try
        {
            var isTypeValid = Enum.IsDefined(typeof(Domain.Enums.SocialMediaType),
                createSocialNetwork.Type);
            if (!isTypeValid)
            {
                return op.Failed("نوع فضای مجازی وارد شده معتبر نمیباشد", HttpStatusCode.BadRequest);
            }
            var allOrders = await unitOfWork.GetAllAsync<Domain.Entities.SocialNetwork.SocialNetwork>();
            int newOrder = allOrders.Any() ? allOrders.Max(x => x.Order) + 1 : 1;
            var socialNetworkEntity = mapper.Map<Domain.Entities.SocialNetwork.SocialNetwork>(createSocialNetwork);
            socialNetworkEntity.Order = newOrder;
            await unitOfWork.CreateAsync(socialNetworkEntity);
            return op.Succeed("اطلاعات با موفقیت ثبت شد");
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<object>> UpdateSocialNetwork(
        SocialNetworkDto.SocialNetworkUpdateDto updateSocialNetwork, Guid id)
    {
        OperationResult<object> op = new("UpdateSocialNetwork");
        try
        {
            if (!Enum.IsDefined(typeof(Domain.Enums.SocialMediaType), updateSocialNetwork.Type))
            {
                return op.Failed("نوع فضای مجازی وارد شده معتبر نمی‌باشد", HttpStatusCode.BadRequest);
            }
            var allSocialNetworks = await unitOfWork.GetAllAsync<Domain.Entities.SocialNetwork.SocialNetwork>();
            var currentEntity = allSocialNetworks.FirstOrDefault(x => x.Id == id);
            if (currentEntity == null)
            {
                return op.Failed("رکورد یافت نشد", HttpStatusCode.NotFound);
            }
            if (updateSocialNetwork.Order != currentEntity.Order)
            {
                if (updateSocialNetwork.Order < 1 || updateSocialNetwork.Order > allSocialNetworks.Count)
                {
                    return op.Failed("ترتیب وارد شده معتبر نمی‌باشد", HttpStatusCode.BadRequest);
                }
                var updatedOrders = allSocialNetworks.Select(item =>
                {
                    if (item.Id == id) return item;
                    if (item.Order >= updateSocialNetwork.Order && item.Order < currentEntity.Order)
                    {
                        item.Order++;
                    }
                    else if (item.Order <= updateSocialNetwork.Order && item.Order > currentEntity.Order)
                    {
                        item.Order--;
                    }
                    return item;
                }).ToList();
                foreach (var item in updatedOrders)
                {
                    await unitOfWork.UpdateAsync(item);
                }
            }
            var updatedEntity = mapper.Map(updateSocialNetwork, currentEntity);
            await unitOfWork.UpdateAsync(updatedEntity);
            return op.Succeed("اطلاعات با موفقیت به‌روزرسانی شد");
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<object>> DeleteSocialNetwork(Guid id)
    {
        OperationResult<object> op = new("DeleteSocialNetwork");
        try
        {
            var entity = await unitOfWork.GetAsync<Domain.Entities.SocialNetwork.SocialNetwork>(
                x => x.Id == id,
                true
            );
            if (entity == null)
            {
                return op.Failed("اطلاعات یافت نشد", HttpStatusCode.NotFound);
            }
            await unitOfWork.DeleteAsync<Domain.Entities.SocialNetwork.SocialNetwork>(id);
            return op.Succeed("اطلاعات با موفقیت حذف شد");
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public OperationResult<List<SocialNetworkDto.SocialMediaTypeDto>?> GetSocialMediaTypes()
    {
        var result = new OperationResult<List<SocialNetworkDto.SocialMediaTypeDto>?>("GetSocialMediaTypes");
        try
        {
            var enumValues = Enum.GetValues(typeof(Domain.Enums.SocialMediaType))
                .Cast<Domain.Enums.SocialMediaType>()
                .Select(value => new SocialNetworkDto.SocialMediaTypeDto
                {
                    Name = value.ToString(),
                    Value = (int)value
                })
                .ToList();
            return result.Succeed("لیست شبکه‌های اجتماعی با موفقیت دریافت شد", HttpStatusCode.OK, enumValues);
        }
        catch (Exception ex)
        {
            return result.Failed("خطا در دریافت شبکه‌های اجتماعی", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
}