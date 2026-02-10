using Landing.Application.Common.Models;
using Landing.Application.Features.SocialNetwork.DTOs;

namespace Landing.Application.Features.SocialNetwork;
public interface ISocialNetwork
{
    Task<OperationResult<SocialNetworkDto.SocialNetworkGetDto>> GetSocialNetworksAsync(int take, int skip);
    Task<OperationResult<SocialNetworkDto.SocialNetworkGetDto>> SocialNetworkSearch(
        SocialNetworkDto.SocialNetworkSearchDto search, string? include, int skip, int take, bool orderByDescending,
        string? orderByProperty);
    Task<OperationResult<int>> SocialNetworkSearchCount(SocialNetworkDto.SocialNetworkSearchDto search, string? include);
    Task<OperationResult<object>> CreateSocialNetwork(SocialNetworkDto.SocialNetworkCreateDto createSocialNetwork);
    Task<OperationResult<object>> UpdateSocialNetwork(SocialNetworkDto.SocialNetworkUpdateDto updateSocialNetwork , Guid id);
    Task<OperationResult<object>> DeleteSocialNetwork(Guid id);
    OperationResult<List<SocialNetworkDto.SocialMediaTypeDto>?> GetSocialMediaTypes();
}