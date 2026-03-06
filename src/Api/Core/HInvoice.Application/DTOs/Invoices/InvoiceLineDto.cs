namespace HInvoice.Application.DTOs.Invoices;

public sealed record InvoiceLineDto
{
    public Guid Id { get; init; }
    public required string ItemName { get; init; }
    public string? Description { get; init; }
    public decimal Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public required string UnitTypeName { get; init; }
    public required Guid UnitTypeId { get; init; }
    public required string CurrencyCode { get; init; }
    public required Guid CurrencyId { get; init; }
    public decimal Total => Quantity * UnitPrice;
}
