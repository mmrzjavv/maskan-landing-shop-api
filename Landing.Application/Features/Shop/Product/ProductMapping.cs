using AutoMapper;
using Landing.Domain.Entities.Shop;
using static Landing.Application.Features.Shop.Product.DTOs.ProductDto;

namespace Landing.Application.Features.Shop.Product;

public class ProductMapping : Profile
{
    public ProductMapping()
    {
        CreateMap<Domain.Entities.Shop.Product, GetProductDto>()
            .ForMember(d => d.CategoryIds, o => o.MapFrom(s => s.ProductCategories.Select(pc => pc.CategoryId).ToList()))
            .ForMember(d => d.CustomFields, o => o.Ignore());
        CreateMap<Domain.Entities.Shop.Product, ProductListDto>();
        CreateMap<CreateProductDto, Domain.Entities.Shop.Product>()
            .ForMember(d => d.Slug, o => o.MapFrom(s => s.Name.ToLowerInvariant().Replace(" ", "-")));
    }
}
