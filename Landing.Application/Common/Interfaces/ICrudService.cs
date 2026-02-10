using Landing.Application.Common.Models;
namespace Landing.Application.Common.Interfaces;
public interface ICrudService<TEntity, TCreateDto, TUpdateDto, TGetDto> : IApplicationService
    where TEntity : class
    where TCreateDto : class
    where TUpdateDto : class
    where TGetDto : class
{
    Task<OperationResult<object>> CreateAsync(TCreateDto createDto);
    Task<OperationResult<TGetDto>> GetByIdAsync(Guid id);
    Task<OperationResult<object>> UpdateAsync(Guid id, TUpdateDto updateDto);
    Task<OperationResult<object>> DeleteAsync(Guid id);
}