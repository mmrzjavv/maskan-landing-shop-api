using Carter;
using Carter.OpenApi;
using Landing.Application.Features.SocialNetwork;
using Landing.Application.Features.SocialNetwork.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Landing.Api.Endpoint.Modules;

public class SocialNetworkEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/social-networks")
            .WithTags("SocialNetwork")
            .IncludeInOpenApi();

        group.MapGet("/", GetSocialNetworks).AllowAnonymous();
        group.MapPost("/", CreateSocialNetwork).RequireAuthorization();
        group.MapGet("/search", SocialNetworkSearch).AllowAnonymous();
        group.MapGet("/search/count", SocialNetworkSearchCount).AllowAnonymous();
        group.MapPut("/{id:guid}", UpdateSocialNetwork).RequireAuthorization();
        group.MapDelete("/{id:guid}", DeleteSocialNetwork).RequireAuthorization();
        group.MapGet("/social-media-types", GetSocialMediaTypes).AllowAnonymous();
    }

    private IResult HandleResult(dynamic result)
    {
        return !result.Success 
            ? Results.Json(result, statusCode: (int)result.Status) 
            : Results.Ok(result);
    }

    private async Task<IResult> GetSocialNetworks(
        [FromServices] ISocialNetwork socialNetworkService,
        [FromQuery] int take, 
        int skip)
    {
        var result = await socialNetworkService.GetSocialNetworksAsync(take, skip);
        return HandleResult(result);
    }

    private async Task<IResult> CreateSocialNetwork(
        [FromServices] ISocialNetwork socialNetworkService,
        [FromBody] SocialNetworkDto.SocialNetworkCreateDto createSocialNetwork)
    {
        var result = await socialNetworkService.CreateSocialNetwork(createSocialNetwork);
        return HandleResult(result);
    }

    private async Task<IResult> SocialNetworkSearch(
        [FromServices] ISocialNetwork socialNetworkService,
        [FromQuery] Guid? id,
        [FromQuery] string? title,
        [FromQuery] string? url,
        [FromQuery] int? type,
        [FromQuery] int? order,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include, 
        [FromQuery] int take, 
        [FromQuery] int skip, 
        [FromQuery] bool orderByDescending, 
        [FromQuery] string? orderByProperty)
    {
        var search = new SocialNetworkDto.SocialNetworkSearchDto
        {
            Id = id,
            Title = title,
            Url = url,
            Type = type,
            Order = order,
            CreateDate = createDate
        };
        var result = await socialNetworkService.SocialNetworkSearch(search, include, skip, take, orderByDescending, orderByProperty);
        return HandleResult(result);
    }

    private async Task<IResult> SocialNetworkSearchCount(
        [FromServices] ISocialNetwork socialNetworkService,
        [FromQuery] Guid? id,
        [FromQuery] string? title,
        [FromQuery] string? url,
        [FromQuery] int? type,
        [FromQuery] int? order,
        [FromQuery] DateTime? createDate,
        [FromQuery] string? include)
    {
        var search = new SocialNetworkDto.SocialNetworkSearchDto
        {
            Id = id,
            Title = title,
            Url = url,
            Type = type,
            Order = order,
            CreateDate = createDate
        };
        var result = await socialNetworkService.SocialNetworkSearchCount(search, include);
        return HandleResult(result);
    }

    private async Task<IResult> UpdateSocialNetwork(
        [FromServices] ISocialNetwork socialNetworkService,
        [FromBody] SocialNetworkDto.SocialNetworkUpdateDto updateSocialNetwork, 
        [FromRoute] Guid id)
    {
        var result = await socialNetworkService.UpdateSocialNetwork(updateSocialNetwork, id);
        return HandleResult(result);
    }

    private async Task<IResult> DeleteSocialNetwork(
        [FromServices] ISocialNetwork socialNetworkService,
        Guid id)
    {
        var result = await socialNetworkService.DeleteSocialNetwork(id);
        return HandleResult(result);
    }

    private IResult GetSocialMediaTypes(
        [FromServices] ISocialNetwork socialNetworkService)
    {
        var result = socialNetworkService.GetSocialMediaTypes();
        return HandleResult(result);
    }
}
