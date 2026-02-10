using Landing.Application.Common.Models;
using Landing.Application.Features.Guide.DTOs;

namespace Landing.Application.Features.Guide;
public interface IGuide
{
    Task<OperationResult<bool>> CreateGuide(GuideDto.GuideCommandDto create , Guid userId);
    Task<OperationResult<GuideDto.GuideGetDto>> GetGuides(int skip , int take);
    Task<OperationResult<GuideDto.GuideGetDto?>> GetGuideById(Guid id);
    Task<OperationResult<bool>> DeleteGuide(Guid id);
    Task<OperationResult<bool>> UpdateGuide(Guid id, GuideDto.GuideCommandDto update);
    Task<OperationResult<GuideDto.GuideGetDto>> GuideSearch(GuideDto.GuideSearchDto guideSearchDto, string? include, int skip, int take);
    Task<OperationResult<int>> GuideSearchCount(GuideDto.GuideSearchDto guideSearchDto, string? include);
}