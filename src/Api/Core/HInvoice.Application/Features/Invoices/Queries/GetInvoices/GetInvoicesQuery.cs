using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Invoices.Queries.GetInvoices;

public sealed record GetInvoicesQuery : BaseListQuery<InvoiceListDto>
{
    public Guid? CustomerId { get; init; }
    public DateTimeOffset? FromDate { get; init; }
    public DateTimeOffset? ToDate { get; init; }
}
