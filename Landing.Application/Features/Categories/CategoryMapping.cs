using AutoMapper;
using Landing.Application.Features.Categories.DTOs;

namespace Landing.Application.Features.Categories;
public class CategoryMapping : Profile
{
    public CategoryMapping()
    {
        CreateMap<Domain.Entities.Magazines.Category.MagazineCategory, CategoryDto.CategoryGetDto>().ReverseMap();
        CreateMap<Domain.Entities.Magazines.Category.MagazineCategory, CategoryDto.CategoryCommandDto>().ReverseMap();
    }
}