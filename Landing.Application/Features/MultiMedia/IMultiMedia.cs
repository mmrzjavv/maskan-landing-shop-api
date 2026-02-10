using Landing.Application.Common.Models;
using Landing.Application.Features.MultiMedia.DTOs;

namespace Landing.Application.Features.MultiMedia;
public interface IMultiMedia
{
    Task<OperationResult<bool>> CreateMultiMedia(MultiMediaDto.MultiMediaCommandDto create , Guid userId);
    Task<OperationResult<MultiMediaDto.MultiMediaGetDto>> GetMultiMedia(int skip , int take);
    Task<OperationResult<bool>> DeleteMultiMedia(Guid id);
    Task<OperationResult<bool>> UpdateMultiMedia(Guid id, MultiMediaDto.MultiMediaCommandDto update);
    Task<OperationResult<MultiMediaDto.MultiMediaGetDto?>> GetMultiMediaById(Guid id);
    Task<OperationResult<MultiMediaDto.MultiMediaGetDto>> MultiMediaSearch(MultiMediaDto.MultiMediaSearchDto multiMediaSearchDto, string? include, int skip, int take);
    Task<OperationResult<int>> MultiMediaSearchCount(MultiMediaDto.MultiMediaSearchDto multiMediaSearchDto, string? include);
}