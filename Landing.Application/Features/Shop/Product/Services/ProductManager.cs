using System.Net;
using AutoMapper;
using Landing.Application.Common.Models;
using Landing.Domain.Entities.Shop;
using Landing.Domain.Enums;
using Landing.Domain.Interfaces.Repositories;
using static Landing.Application.Features.Shop.Product.DTOs.ProductDto;

namespace Landing.Application.Features.Shop.Product.Services;

public class ProductManager : IProduct
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IShopProductRepository _shopProductRepo;
    private readonly IMapper _mapper;

    public ProductManager(IUnitOfWork unitOfWork, IShopProductRepository shopProductRepo, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _shopProductRepo = shopProductRepo;
        _mapper = mapper;
    }

    public async Task<OperationResult<GetProductDto>> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetProductDto>("CreateProduct");
        try
        {
            var slug = Slugify(dto.Name);
            var exists = await _shopProductRepo.ExistsBySlugAsync(slug, null, cancellationToken);
            if (exists)
                return op.Failed("Product with same name already exists", HttpStatusCode.Conflict);

            var entity = _mapper.Map<Domain.Entities.Shop.Product>(dto);
            entity.Slug = slug;
            entity.CreateDate = DateTime.UtcNow;
            await _unitOfWork.CreateAsync(entity);

            if (dto.CategoryIds?.Count > 0)
                await _shopProductRepo.AddCategoriesAsync(entity.Id, dto.CategoryIds, cancellationToken);
            if (dto.CustomFieldValues?.Count > 0)
            {
                var vals = dto.CustomFieldValues.Select(fv => (fv.FieldId, fv.Value)).ToList();
                await _shopProductRepo.SetFieldValuesAsync(entity.Id, vals, cancellationToken);
            }

            return await GetByIdAsync(entity.Id, false, cancellationToken);
        }
        catch (Exception ex)
        {
            return op.Failed("Error creating product", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<GetProductDto>> UpdateAsync(Guid id, UpdateProductDto dto, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetProductDto>("UpdateProduct");
        try
        {
            var entity = await _unitOfWork.GetAsync<Domain.Entities.Shop.Product>(p => p.Id == id, false);
            if (entity == null)
                return op.Failed("Product not found", HttpStatusCode.NotFound);

            entity.Name = dto.Name;
            entity.Slug = Slugify(dto.Name);
            entity.Description = dto.Description;
            entity.Price = dto.Price;
            entity.Stock = dto.Stock;
            entity.ImageUrl = dto.ImageUrl;
            entity.IsActive = dto.IsActive;
            entity.ModifyDate = DateTime.UtcNow;
            await _unitOfWork.UpdateAsync(entity);

            await _shopProductRepo.ClearCategoriesAsync(id, cancellationToken);
            if (dto.CategoryIds?.Count > 0)
                await _shopProductRepo.AddCategoriesAsync(id, dto.CategoryIds, cancellationToken);

            await _shopProductRepo.ClearFieldValuesAsync(id, cancellationToken);
            if (dto.CustomFieldValues?.Count > 0)
            {
                var vals = dto.CustomFieldValues.Select(fv => (fv.FieldId, fv.Value)).ToList();
                await _shopProductRepo.SetFieldValuesAsync(id, vals, cancellationToken);
            }

            return await GetByIdAsync(id, false, cancellationToken);
        }
        catch (Exception ex)
        {
            return op.Failed("Error updating product", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<GetProductDto>> GetByIdAsync(Guid id, bool forStorefront = false, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<GetProductDto>("GetProduct");
        try
        {
            var entity = await _shopProductRepo.GetByIdWithDetailsAsync(id, cancellationToken);
            if (entity == null)
                return op.Failed("Product not found", HttpStatusCode.NotFound);
            if (forStorefront && !entity.IsActive)
                return op.Failed("Product not available", HttpStatusCode.NotFound);

            var dto = _mapper.Map<GetProductDto>(entity);
            dto.CustomFields = entity.FieldValues.Select(fv => new CustomFieldDto { FieldId = fv.ProductFieldId, Name = fv.ProductField.Name, Value = fv.Value }).ToList();

            if (forStorefront)
            {
                var campaign = await _shopProductRepo.GetActiveCampaignForProductAsync(id, cancellationToken);
                if (campaign != null)
                {
                    dto.CampaignLabel = campaign.Name;
                    dto.CampaignPrice = campaign.Type == CampaignType.Percent
                        ? entity.Price * (1 - (decimal)campaign.Value / 100)
                        : entity.Price - campaign.Value;
                }
            }
            return op.Succeed("OK", HttpStatusCode.OK, dto);
        }
        catch (Exception ex)
        {
            return op.Failed("Error loading product", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<ProductListDto>> GetPagedAsync(int take, int skip, string? search = null, Guid? categoryId = null, bool? isActive = true, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<ProductListDto>("GetPagedProducts");
        try
        {
            var (items, total) = await _shopProductRepo.GetPagedProductsAsync(skip, take, search, categoryId, isActive, cancellationToken);
            var list = items.Select(p => _mapper.Map<ProductListDto>(p)).ToList();
            return op.Succeed("OK", HttpStatusCode.OK, list, total);
        }
        catch (Exception ex)
        {
            return op.Failed("Error listing products", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<object>> DeleteOrDeactivateAsync(Guid id, bool soft = true, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<object>("DeleteProduct");
        try
        {
            var entity = await _unitOfWork.GetAsync<Domain.Entities.Shop.Product>(p => p.Id == id, false);
            if (entity == null)
                return op.Failed("Product not found", HttpStatusCode.NotFound);
            if (soft)
            {
                entity.IsActive = false;
                entity.ModifyDate = DateTime.UtcNow;
                await _unitOfWork.UpdateAsync(entity);
            }
            else
            {
                await _shopProductRepo.DeleteJunctionDataForProductAsync(id, cancellationToken);
                await _unitOfWork.DeleteAsync<Domain.Entities.Shop.Product>(id);
            }
            return op.Succeed("OK");
        }
        catch (Exception ex)
        {
            return op.Failed("Error deleting product", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    public async Task<OperationResult<List<ProductListDto>>> GetStorefrontListAsync(Guid? categoryId = null, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<List<ProductListDto>>("GetStorefrontProducts");
        try
        {
            var items = await _shopProductRepo.GetStorefrontProductsAsync(categoryId, cancellationToken);
            var list = items.Select(p => _mapper.Map<ProductListDto>(p)).ToList();
            foreach (var item in list)
                item.CampaignPrice = null;
            return op.Succeed("OK", HttpStatusCode.OK, list);
        }
        catch (Exception ex)
        {
            return op.Failed("Error listing products", ex.Message, HttpStatusCode.InternalServerError);
        }
    }

    private static string Slugify(string name) => string.Join("-", name.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
