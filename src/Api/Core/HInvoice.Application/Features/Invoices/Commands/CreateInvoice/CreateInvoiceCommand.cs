using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Invoices.Commands.CreateInvoice;

public sealed record CreateInvoiceLineRequest
{
    public required string ItemName { get; init; }
    public string? Description { get; init; }
    public decimal Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public Guid UnitTypeId { get; init; }
    public Guid CurrencyId { get; init; }
}

public sealed record CreateInvoiceCommand : ICommand<Guid>
{
    public required string InvoiceNumber { get; init; }
    public DateTimeOffset InvoiceDate { get; init; }
    public required Guid CustomerId { get; init; }
    public IReadOnlyList<CreateInvoiceLineRequest> InvoiceLines { get; init; } = [];
}
