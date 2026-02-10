using AutoMapper;
using Landing.Application.Features.SocialNetwork.DTOs;

namespace Landing.Application.Features.SocialNetwork;
public class SocialNetworkMapping : Profile
{
    public SocialNetworkMapping()
    {
        CreateMap<SocialNetworkDto.SocialNetworkGetDto, Domain.Entities.SocialNetwork.SocialNetwork>().ReverseMap();
        CreateMap<SocialNetworkDto.SocialNetworkCreateDto, Domain.Entities.SocialNetwork.SocialNetwork>();
        CreateMap<SocialNetworkDto.SocialNetworkUpdateDto, Domain.Entities.SocialNetwork.SocialNetwork>();
        CreateMap<Domain.Enums.SocialMediaType, SocialNetworkDto.SocialMediaTypeDto>();
    }
}