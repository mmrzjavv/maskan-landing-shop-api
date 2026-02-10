using AutoMapper;
using Landing.Application.Features.MultiMedia.DTOs;
using Landing.Domain.Entities.Multimedia;

namespace Landing.Application.Features.MultiMedia;
public class MultiMediaMapping : Profile
{
    public MultiMediaMapping()
    {
        CreateMap<MultiMediaDto.MultiMediaGetDto, Multimedia>().ReverseMap();
    }
}