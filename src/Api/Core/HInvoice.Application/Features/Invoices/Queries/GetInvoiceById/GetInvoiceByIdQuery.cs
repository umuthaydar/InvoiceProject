using HInvoice.Application.DTOs.Invoices;
using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Invoices.Queries.GetInvoiceById;

public sealed record GetInvoiceByIdQuery : IQuery<InvoiceDto>
{
    public required Guid InvoiceId { get; init; }
}
