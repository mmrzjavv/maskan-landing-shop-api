using System.Net;
using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Domain.Entities.Shop;
using Landing.Domain.Interfaces.Repositories;
using static Landing.Application.Features.Shop.Category.DTOs.CategoryDto;

namespace Landing.Application.Features.Shop.Category.Services;

public class ShopCategoryManager : IShopCategory
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IShopCategoryRepository _categoryRepo;
    private readonly IMapper _mapper;

    public ShopCategoryManager(IUnitOfWork unitOfWork, IShopCategoryRepository categoryRepo, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _categoryRepo = categoryRepo;
        _mapper = mapper;
    }

    public async Task<OperationResult<GetCategoryDto>> CreateAsync(CreateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetCategoryDto>("CreateCategory");
        try
        {
            var slug = Slugify(dto.Name);
            var entity = new Domain.Entities.Shop.Category
            {
                ParentId = dto.ParentId,
                Name = dto.Name,
                Slug = slug,
                SortOrder = dto.SortOrder,
                IsActive = dto.IsActive
            };
            await _unitOfWork.CreateAsync(entity);
            return await GetByIdAsync(entity.Id, cancellationToken);
        }
        catch (Exception ex)
        {
            return op.Failed("Error creating category", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<GetCategoryDto>> UpdateAsync(Guid id, UpdateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetCategoryDto>("UpdateCategory");
        try
        {
            var entity = await _unitOfWork.GetAsync<Domain.Entities.Shop.Category>(c => c.Id == id, false);
            if (entity == null)
                return op.Failed("Category not found", HttpStatusCode.NotFound);
            entity.ParentId = dto.ParentId;
            entity.Name = dto.Name;
            entity.Slug = Slugify(dto.Name);
            entity.SortOrder = dto.SortOrder;
            entity.IsActive = dto.IsActive;
            entity.ModifyDate = DateTime.UtcNow;
            await _unitOfWork.UpdateAsync(entity);
            return await GetByIdAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            return op.Failed("Error updating category", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<GetCategoryDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetCategoryDto>("GetCategory");
        try
        {
            var entity = await _categoryRepo.GetByIdAsync(id, cancellationToken);
            if (entity == null)
                return op.Failed("Category not found", HttpStatusCode.NotFound);
            var dto = _mapper.Map<GetCategoryDto>(entity);
            return op.Succeed("OK", HttpStatusCode.OK, dto);
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading category", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<GetCategoryDto>>> GetTreeAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<List<GetCategoryDto>>("GetCategoryTree");
        try
        {
            var all = await _categoryRepo.GetTreeAsync(activeOnly, cancellationToken);
            var roots = all.Where(c => c.ParentId == null).Select(c => MapToTree(c, all)).ToList();
            return op.Succeed("OK", HttpStatusCode.OK, roots);
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading categories", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<GetCategoryDto>>> GetFlatAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<List<GetCategoryDto>>("GetCategoryFlat");
        try
        {
            var list = await _categoryRepo.GetFlatAsync(activeOnly, cancellationToken);
            var dtos = list.Select(c => new GetCategoryDto { Id = c.Id, ParentId = c.ParentId, Name = c.Name, Slug = c.Slug, SortOrder = c.SortOrder, IsActive = c.IsActive, CreateDate = c.CreateDate }).ToList();
            return op.Succeed("OK", HttpStatusCode.OK, dtos);
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading categories", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<object>("DeleteCategory");
        try
        {
            var hasChildren = await _categoryRepo.HasChildrenAsync(id, cancellationToken);
            if (hasChildren)
                return op.Failed("Category has children; remove or reassign them first", HttpStatusCode.BadRequest);
            var deleted = await _unitOfWork.DeleteAsync<Domain.Entities.Shop.Category>(id);
            if (!deleted) return op.Failed("Category not found", HttpStatusCode.NotFound);
            return op.Succeed("OK");
        }
        catch (Exception ex)
        {
            return op.Failed("Error deleting category", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    private static GetCategoryDto MapToTree(Domain.Entities.Shop.Category c, List<Domain.Entities.Shop.Category> all)
    {
        var dto = new GetCategoryDto { Id = c.Id, ParentId = c.ParentId, Name = c.Name, Slug = c.Slug, SortOrder = c.SortOrder, IsActive = c.IsActive, CreateDate = c.CreateDate };
        dto.Children = all.Where(x => x.ParentId == c.Id).Select(x => MapToTree(x, all)).ToList();
        return dto;
    }

    private static string Slugify(string name) => string.Join("-", name.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
