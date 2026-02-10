using Landing.Application.Common.Models;
using static Landing.Application.Features.Shop.SmsBulk.DTOs.SmsBulkDto;

namespace Landing.Application.Features.Shop.SmsBulk;

public interface ISmsBulk
{
    Task<OperationResult<GetSmsBulkDto>> CreateAndEnqueueAsync(CreateSmsBulkDto dto, CancellationToken cancellationToken = default);
    Task<OperationResult<List<GetSmsBulkDto>>> GetPagedAsync(int take, int skip, CancellationToken cancellationToken = default);
    Task<OperationResult<GetSmsBulkDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
