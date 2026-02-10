using Landing.Application.Common.Models;

namespace Landing.Application.Features.Shop.Invoice;

public interface IInvoice
{
    Task<OperationResult<string>> GetInvoiceHtmlAsync(Guid orderId, bool forAdmin, CancellationToken cancellationToken = default);
}
