using Landing.Application.Common.Models;
using Landing.Application.Features.Review.DTOs;

namespace Landing.Application.Features.Review;
public interface IReview
{
    Task<OperationResult<object>> CreateReview(ReviewDto.ReviewCreateDto reviewCreateDto);
    Task<OperationResult<object>> UpdateAnswer(Guid id, ReviewDto.ReviewUpdateDto reviewUpdateDto);
    Task<OperationResult<ReviewDto.ReviewGetDto>> GetReview(int take, int skip, bool? approved);
    Task<OperationResult<ReviewDto.ReviewGetDto>> GetAllReviews(ReviewDto.ReviewSearchDto searchDto, string? include,
        int skip, int take);
    Task<OperationResult<ReviewDto.ReviewGetDto?>> GetReviewById(Guid id);
    Task<OperationResult<object>> UpdateConfirmation(Guid id);
    Task<OperationResult<ReviewDto.ReviewGetDto>> ReviewSearch (ReviewDto.ReviewSearchDto searchDto , string? include , int skip, int take);
    Task<OperationResult<int>> ReviewSearchCount(ReviewDto.ReviewSearchDto searchDto, string? include);
}