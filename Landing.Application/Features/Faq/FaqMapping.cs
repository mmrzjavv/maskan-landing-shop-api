using AutoMapper;
using static Landing.Application.Features.Faq.DTOs.FaqDto;
namespace Landing.Application.Features.Faq
{
    public class FaqMapping : Profile
    {
        public FaqMapping()
        {
            CreateMap<Domain.Entities.Faq.Faq, FaqGetDto>()
                .ForMember(dest => dest.FaqTitle, opt => opt.MapFrom(src => src.FaqTitle))
                .ForMember(dest => dest.FaqAnswer, opt => opt.MapFrom(src => src.FaqAnswer))
                .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
                .ForMember(dest => dest.FaqTypeId, opt => opt.MapFrom(src => src.FaqTypeId))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId));
            CreateMap<FaqCreateDto, Domain.Entities.Faq.Faq>()
                 .ForMember(dest => dest.FaqTitle, opt => opt.MapFrom(src => src.FaqTitle))
                 .ForMember(dest => dest.FaqAnswer, opt => opt.MapFrom(src => src.FaqAnswer))
                 .ForMember(dest => dest.Active, opt => opt.MapFrom(src => src.Active))
                 .ForMember(dest => dest.FaqTypeId, opt => opt.MapFrom(src => src.FaqTypeId));
        }
    }
}