using AutoMapper;
using Landing.Application.Features.Review.DTOs;
using Landing.Domain.Entities.Review;

namespace Landing.Application.Features.Review;
public class ReviewMapping : Profile
{
    public ReviewMapping()
    {
        CreateMap<Reviews, ReviewDto.ReviewCreateDto>().ReverseMap();
        CreateMap<Reviews, ReviewDto.ReviewGetDto>().ReverseMap();
        CreateMap<Reviews, ReviewDto.ReviewUpdateDto>().ReverseMap();
    }
}