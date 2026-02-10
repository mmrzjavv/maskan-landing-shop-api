using Landing.Application.Common.Models;
using Landing.Application.Features.Categories.DTOs;

namespace Landing.Application.Features.Categories;
public interface ICategory
{
    Task<OperationResult<bool>> CreateCategory(CategoryDto.CategoryCommandDto create);
    Task<OperationResult<bool>> UpdateCategory(Guid id, CategoryDto.CategoryCommandDto update);
    Task<OperationResult<bool>> DeleteCategory(Guid id);
    Task<OperationResult<CategoryDto.CategoryGetDto>> CategorySearch(CategoryDto.CategorySearchDto categorySearchDto,
        string? include,
        int skip, int take);
    Task<OperationResult<int>> CategorySearchCount(CategoryDto.CategorySearchDto categorySearchDto, string? include);
    Task<OperationResult<CategoryDto.CategoryGetDto>> GetCategories(
        int skip, int take, int? magazineType);
    Task<OperationResult<CategoryDto.CategoryGetDto?>> GetCategoryById(Guid id, string? include = null);
    Task<OperationResult<bool>> CategoryExists(Guid id);
    Task<OperationResult<CategoryDto.CategoryGetDto>> GetCategoriesByMagazineType(int magazineType, int skip = 0, int take = 10);
}