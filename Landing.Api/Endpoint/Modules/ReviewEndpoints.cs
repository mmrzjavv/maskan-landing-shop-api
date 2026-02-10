using Carter;
using Carter.OpenApi;
using Landing.Application.Features.Review;
using Landing.Application.Features.Review.DTOs;
using Landing.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Landing.Api.Endpoint.Modules;

public class ReviewEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/review")
            .WithTags("Review")
            .IncludeInOpenApi();

        group.MapGet("/", GetReviews).AllowAnonymous();
        group.MapGet("/{id}", GetReviewById).AllowAnonymous();
        group.MapGet("/all-reviews", GetAllReviews).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(), UserRole.SupportSupervisor.ToString() , UserRole.SystemAdministrator.ToString()));
        group.MapGet("/search", ReviewSearch).AllowAnonymous();
        group.MapGet("/search/count", ReviewSearchCount).AllowAnonymous();
        group.MapPost("/", CreateReview).AllowAnonymous();
        group.MapPut("/{id:guid}/answer", UpdateAnswer).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(), UserRole.SupportSupervisor.ToString() , UserRole.SystemAdministrator.ToString()));
        group.MapPatch("/{id:guid}/confirmation", UpdateConfirmation).RequireAuthorization(policy =>
            policy.RequireRole(UserRole.PublicRelationsWriter.ToString(), UserRole.SupportSupervisor.ToString(), UserRole.SystemAdministrator.ToString()));
    }

    private IResult HandleResult(dynamic result)
    {
        return !result.Success
            ? Results.Json(result, statusCode: (int)result.Status)
            : Results.Ok(result);
    }

    private async Task<IResult> GetReviews(
        [FromServices] IReview reviewService,
        [FromQuery] int take,
        int skip,
        bool? approved)
    {
        var result = await reviewService.GetReview(take, skip, approved);
        return HandleResult(result);
    }

    private async Task<IResult> GetReviewById(
        [FromServices] IReview reviewService,
        [FromRoute] Guid id)
    {
        var result = await reviewService.GetReviewById(id);
        return HandleResult(result);
    }

    private async Task<IResult> GetAllReviews(
        [FromServices] IReview reviewService,
        [FromBody] ReviewDto.ReviewSearchDto search,
        string? include,
        int take,
        int skip)
    {
        var result = await reviewService.GetAllReviews(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> ReviewSearch(
        [FromServices] IReview reviewService,
        [FromQuery] Guid? id,
        [FromQuery] string? fullname,
        [FromQuery] string? mobile,
        [FromQuery] string? text,
        [FromQuery] string? answer,
        [FromQuery] int? rate,
        [FromQuery] bool? isAccept,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include,
        [FromQuery] int take,
        [FromQuery] int skip)
    {
        var search = new ReviewDto.ReviewSearchDto
        {
            Id = id,
            Fullname = fullname,
            Mobile = mobile,
            Text = text,
            Answer = answer,
            Rate = rate,
            IsAccept = isAccept,
            CreateDate = createDate
        };
        var result = await reviewService.ReviewSearch(search, include, skip, take);
        return HandleResult(result);
    }

    private async Task<IResult> ReviewSearchCount(
        [FromServices] IReview reviewService,
        [FromQuery] Guid? id,
        [FromQuery] string? fullname,
        [FromQuery] string? mobile,
        [FromQuery] string? text,
        [FromQuery] string? answer,
        [FromQuery] int? rate,
        [FromQuery] bool? isAccept,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include)
    {
        var search = new ReviewDto.ReviewSearchDto
        {
            Id = id,
            Fullname = fullname,
            Mobile = mobile,
            Text = text,
            Answer = answer,
            Rate = rate,
            IsAccept = isAccept,
            CreateDate = createDate
        };
        var result = await reviewService.ReviewSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> CreateReview(
        [FromServices] IReview reviewService,
        [FromBody] ReviewDto.ReviewCreateDto reviewCreateDto)
    {
        var result = await reviewService.CreateReview(reviewCreateDto);
        return HandleResult(result);
    }

    private async Task<IResult> UpdateAnswer(
        [FromServices] IReview reviewService,
        Guid id,
        [FromBody] ReviewDto.ReviewUpdateDto reviewUpdateDto)
    {
        var result = await reviewService.UpdateAnswer(id, reviewUpdateDto);
        return HandleResult(result);
    }

    private async Task<IResult> UpdateConfirmation(
        [FromServices] IReview reviewService,
        Guid id)
    {
        var result = await reviewService.UpdateConfirmation(id);
        return HandleResult(result);
    }
}