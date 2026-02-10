using System.Net;
using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Application.Features.Categories.DTOs;
using Landing.Domain.Enums;
using Landing.Domain.Interfaces.Repositories;
using Landing.Domain.Interfaces.Services;

namespace Landing.Application.Features.Categories.Services;
public class CategoryManager(IUnitOfWork unitOfWork, IMapper mapper, IGenericSearchService genericSearchService)
    : ICategory
{
    public async Task<OperationResult<bool>> CreateCategory(CategoryDto.CategoryCommandDto create)
    {
        OperationResult<bool> op = new("category");
        try
        {
            if (!(Enum.IsDefined(typeof(MagazineTypeEnum), create.MagazineType)))
            {
                return op.Failed("نوع مجله انتخاب شده نا معتبر میباشد", HttpStatusCode.BadRequest);
            }
            var category = mapper.Map<Domain.Entities.Magazines.Category.MagazineCategory>(create);
            await unitOfWork.CreateAsync<Domain.Entities.Magazines.Category.MagazineCategory>(category);
            return op.Succeed("عملیات با موفقیت انجام شد");
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<bool>> UpdateCategory(Guid id, CategoryDto.CategoryCommandDto update)
    {
        OperationResult<bool> op = new("category");
        try
        {
            if (!(Enum.IsDefined(typeof(MagazineTypeEnum), update.MagazineType)))
            {
                return op.Failed("نوع مجله انتخاب شده نا معتبر میباشد", HttpStatusCode.BadRequest);
            }
            var existingCategory = await unitOfWork.GetAsync<Domain.Entities.Magazines.Category.MagazineCategory>(x => x.Id == id, true);
            if (existingCategory is null)
            {
                return op.Failed("اطلاعات جهت بروزرسانی یافت نشد", HttpStatusCode.NotFound);
            }
            existingCategory.Title = update.Title;
            existingCategory.Description = update.Description;
            existingCategory.MagazineType = update.MagazineType;
            await unitOfWork.UpdateAsync<Domain.Entities.Magazines.Category.MagazineCategory>(existingCategory);
            return op.Succeed("عملیات با موفقیت انجام شد");
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<bool>> DeleteCategory(Guid id)
    {
        OperationResult<bool> op = new("category");
        try
        {
            var data = await unitOfWork.GetAsync<Domain.Entities.Magazines.Category.MagazineCategory>(x => x.Id == id, true);
            if (data is null)
            {
                return op.Failed("اطلاعات جهت حذف یافت نشد", HttpStatusCode.NotFound);
            }
            await unitOfWork.DeleteAsync<Domain.Entities.Magazines.Category.MagazineCategory>(id);
            return op.Succeed("عملیات با موفقیت انجام شد");
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<CategoryDto.CategoryGetDto>> CategorySearch(CategoryDto.CategorySearchDto categorySearchDto, string? include, int skip, int take)
    {
        var op = new OperationResult<CategoryDto.CategoryGetDto>("CategorySearch");
        try
        {
            var searchTerms = genericSearchService.CreateDictionaryFromDto(categorySearchDto);
            var result =
                await genericSearchService.SearchAsync<Domain.Entities.Magazines.Category.MagazineCategory>(searchTerms,
                    include, true, skip, take);
            var mappedResult = mapper.Map<List<CategoryDto.CategoryGetDto>>(result);
            return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, mappedResult, result.Count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در جستجو", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<int>> CategorySearchCount(CategoryDto.CategorySearchDto categorySearchDto, string? include)
    {
        var op = new OperationResult<int>("CategorySearchCount");
        try
        {
            var searchTerms = genericSearchService.CreateDictionaryFromDto(categorySearchDto);
            var count = await genericSearchService.CountAsync<Domain.Entities.Magazines.Category.MagazineCategory>(searchTerms, include);
            return op.Succeed("تعداد با موفقیت محاسبه شد", HttpStatusCode.OK, count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در محاسبه تعداد", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<CategoryDto.CategoryGetDto>> GetCategories(int skip, int take, int? magazineType)
    {
        OperationResult<CategoryDto.CategoryGetDto> op = new("category");
        try
        {
            var result =
                await unitOfWork.GetPagedListAsync<Domain.Entities.Magazines.Category.MagazineCategory>(take, skip);
            if (magazineType is not null)
            {
                result = result.Where(x => x.MagazineType == magazineType).ToList();
            }
            return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK,
                mapper.Map<List<CategoryDto.CategoryGetDto>>(result), result.Count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<CategoryDto.CategoryGetDto?>> GetCategoryById(Guid id, string? include = null)
    {
        OperationResult<CategoryDto.CategoryGetDto?> op = new("category");
        try
        {
            var category = await unitOfWork.GetAsync<Domain.Entities.Magazines.Category.MagazineCategory>(x => x.Id == id, true);
            if (category is null)
            {
                return op.Failed("دسته بندی یافت نشد", HttpStatusCode.NotFound);
            }
            var categoryDto = mapper.Map<CategoryDto.CategoryGetDto>(category);
            return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK, categoryDto);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<bool>> CategoryExists(Guid id)
    {
        OperationResult<bool> op = new("category");
        try
        {
            var exists = await unitOfWork.ExistsAsync<Domain.Entities.Magazines.Category.MagazineCategory>(x => x.Id == id);
            return op.Succeed("بررسی وجود دسته بندی با موفقیت انجام شد", HttpStatusCode.OK, exists);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در بررسی وجود دسته بندی", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
    public async Task<OperationResult<CategoryDto.CategoryGetDto>> GetCategoriesByMagazineType(int magazineType, int skip = 0, int take = 10)
    {
        OperationResult<CategoryDto.CategoryGetDto> op = new("category");
        try
        {
            if (!(Enum.IsDefined(typeof(MagazineTypeEnum), magazineType)))
            {
                return op.Failed("نوع مجله انتخاب شده نا معتبر میباشد", HttpStatusCode.BadRequest);
            }
            var result = await unitOfWork.GetPagedListAsync<Domain.Entities.Magazines.Category.MagazineCategory>(take, skip);
            var filteredResult = result.Where(x => x.MagazineType == magazineType).ToList();
            return op.Succeed("اطلاعات با موفقیت یافت شد", HttpStatusCode.OK,
                mapper.Map<List<CategoryDto.CategoryGetDto>>(filteredResult), filteredResult.Count);
        }
        catch (Exception ex)
        {
            return op.Failed("خطا در طی عملیات", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
}