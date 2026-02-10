using AutoMapper;
using Landing.Domain.Entities.Shop;
using static Landing.Application.Features.Shop.Category.DTOs.CategoryDto;

namespace Landing.Application.Features.Shop.Category;

public class CategoryMapping : Profile
{
    public CategoryMapping()
    {
        CreateMap<Domain.Entities.Shop.Category, GetCategoryDto>()
            .ForMember(d => d.Children, o => o.Ignore());
        CreateMap<CreateCategoryDto, Domain.Entities.Shop.Category>()
            .ForMember(d => d.Slug, o => o.MapFrom(s => s.Name.ToLowerInvariant().Replace(" ", "-")));
    }
}
