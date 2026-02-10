using AutoMapper;
using Landing.Application.Features.Guide.DTOs;

namespace Landing.Application.Features.Guide;
public class GuideMapping : Profile
{
    public GuideMapping()
    {
        CreateMap<GuideDto.GuideGetDto, Domain.Entities.Guide.Guide>().ReverseMap();
    }
}