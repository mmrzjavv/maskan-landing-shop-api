using System.Net;
using System.Text;
using Landing.Application.Common.Models;
using Landing.Application.Features.Shop.Invoice;
using Landing.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Landing.Infrastructure.Features.Shop.Invoice;

public class InvoiceManager : IInvoice
{
    private readonly LandingContext _context;

    public InvoiceManager(LandingContext context)
    {
        _context = context;
    }

    public async Task<OperationResult<string>> GetInvoiceHtmlAsync(Guid orderId, bool forAdmin, CancellationToken cancellationToken = default)
    {
        var op = new OperationResult<string>("GetInvoice");
        try
        {
            var order = await _context.Orders.AsNoTracking().Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
            if (order == null) return op.Failed("Order not found", HttpStatusCode.NotFound);

            var sb = new StringBuilder();
            sb.Append("<html><body>");
            sb.Append($"<h1>Invoice #{order.Id:N}</h1>");
            sb.Append($"<p>Date: {order.CreateDate:yyyy-MM-dd}</p>");
            sb.Append($"<p>Total: {order.FinalTotal}</p>");
            sb.Append("<table><tr><th>Product</th><th>Qty</th><th>Price</th></tr>");
            foreach (var item in order.OrderItems)
                sb.Append($"<tr><td>{item.ProductNameSnapshot}</td><td>{item.Quantity}</td><td>{item.UnitPrice * item.Quantity}</td></tr>");
            sb.Append("</table></body></html>");

            return op.Succeed("OK", HttpStatusCode.OK, sb.ToString());
        }
        catch (Exception ex)
        {
            return op.Failed("Error generating invoice", ex.Message, HttpStatusCode.InternalServerError);
        }
    }
}

