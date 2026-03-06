using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Invoices.Commands.UpdateInvoice;

public sealed record UpdateInvoiceLineRequest
{
    public Guid? Id { get; init; }
    public required string ItemName { get; init; }
    public required string Description { get; init; }
    public decimal Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public required Guid UnitTypeId { get; init; }
    public required Guid CurrencyId { get; init; }
}

public sealed record UpdateInvoiceCommand : ICommand
{
    public Guid InvoiceId { get; init; }
    public required string InvoiceNumber { get; init; }
    public DateTimeOffset InvoiceDate { get; init; }
    public required Guid CustomerId { get; init; }
    public List<UpdateInvoiceLineRequest> InvoiceLines { get; init; } = [];
}
