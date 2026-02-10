using AutoMapper;
using Landing.Domain.Entities.Magazines.MagazineImage;
using static Landing.Application.Features.Magazine.DTOs.MagazineDto;
namespace Landing.Application.Features.Magazine
{
    public class MagazineMapping : Profile
    {
        public MagazineMapping()
        {
            CreateMap<MagazineImage, MagazineGetImageDto>()
                .ForMember(d => d.MagazineId, opt => opt.MapFrom(src => src.MagazineId))
                .ForMember(d => d.ImageAddress, opt => opt.MapFrom(src => src.ImageAddress))
                .ForMember(d => d.ImageId, opt => opt.MapFrom(src => src.Id));
            CreateMap<Domain.Entities.Magazines.Magazine.Magazine, MagazineGetpreviewDto>()
                .ForMember(d => d.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(d => d.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(d => d.Text, opt => opt.MapFrom(src => src.Text))
                .ForMember(d => d.MagazineType, opt => opt.MapFrom(src => src.Type))
                .ForMember(d => d.Active, opt => opt.MapFrom(src => src.Active));
            CreateMap<Domain.Entities.Magazines.Magazine.Magazine, MagazineGetTextDto>()
                .ForMember(d => d.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(d => d.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(d => d.Text, opt => opt.MapFrom(src => src.Text))
                .ForMember(d => d.MagazineType, opt => opt.MapFrom(src => src.Type))
                .ForMember(d => d.Active, opt => opt.MapFrom(src => src.Active));
            CreateMap<MagazineSearchDto, Domain.Entities.Magazines.Magazine.Magazine>().ReverseMap();
            CreateMap<Domain.Entities.Magazines.Magazine.Magazine, MagazineSearchReciveDto>().ReverseMap();
        }
    }
}