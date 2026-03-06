using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Invoices.Commands.DeleteInvoice;

public sealed record DeleteInvoiceCommand : ICommand
{
    public required Guid InvoiceId { get; init; }
}
