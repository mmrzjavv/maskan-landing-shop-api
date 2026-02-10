using AutoMapper;
using static Landing.Application.Features.FaqType.DTOs.FaqTypeDto;
namespace Landing.Application.Features.FaqType
{
    public class FaqTypeMapping : Profile
    {
        public FaqTypeMapping()
        {
            CreateMap<Domain.Entities.FaqType.FaqType , FaqTypeGetRes>().ReverseMap();
        }
    }
}