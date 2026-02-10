using AutoMapper;
using Landing.Domain.Entities.Shop;
using static Landing.Application.Features.Shop.DiscountCode.DTOs.DiscountCodeDto;

namespace Landing.Application.Features.Shop.DiscountCode;

public class DiscountCodeMapping : Profile
{
    public DiscountCodeMapping()
    {
        CreateMap<Domain.Entities.Shop.DiscountCode, GetDiscountCodeDto>();
        CreateMap<CreateDiscountCodeDto, Domain.Entities.Shop.DiscountCode>();
    }
}
