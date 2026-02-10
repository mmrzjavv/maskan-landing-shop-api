using Landing.Application.Common.Models;
namespace Landing.Application.Common.Interfaces;
public interface ISearchService<TEntity, TSearchDto, TGetDto> : IApplicationService
    where TEntity : class
    where TSearchDto : class
    where TGetDto : class
{
    Task<OperationResult<List<TGetDto>>> SearchAsync(TSearchDto searchDto, string? include, int skip, int take);
    Task<OperationResult<int>> SearchCountAsync(TSearchDto searchDto, string? include);
}