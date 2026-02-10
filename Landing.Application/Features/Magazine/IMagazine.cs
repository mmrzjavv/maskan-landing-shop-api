using Landing.Application.Common.Models;
using static Landing.Application.Features.Magazine.DTOs.MagazineDto;
namespace Landing.Application.Features.Magazine
{
    public interface IMagazine
    {
        Task<OperationResult<object>> CreateMagazine(MagazineCreateDto magazine, Guid userId);
        Task<OperationResult<object>> UpdateMagazine(Guid id, MagazineUpdateDto magazine);
        Task<OperationResult<object>> DeleteMagazine(Guid magazineId);
        Task<OperationResult<MagazineSearchReciveDto?>> GetMagazineById(Guid id);
        Task<OperationResult<MagazineGetpreviewDto>> GetMagazines(int take, int skip, int magazineType, string? searchParameter);
        Task<OperationResult<MagazineGetTextDto?>> GetMagazineText(Guid magazineId);
        Task<OperationResult<MagazineGetImageDto>> GetMagazineImage(Guid magazineId , int take, int skip);
        Task<OperationResult<EnumValueDto>> GetMagazineTypes();
        Task<OperationResult<MagazineSearchReciveDto>> MagazineSearch(MagazineSearchDto magazine , string? include ,Guid? categoryId, int skip, int take);
        Task<OperationResult<int>> MagazineSearchCount(MagazineSearchDto magazine, string? include, Guid categoryId);
    }
}