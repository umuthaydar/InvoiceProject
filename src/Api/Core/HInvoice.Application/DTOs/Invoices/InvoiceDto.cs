namespace HInvoice.Application.DTOs.Invoices;

public sealed record InvoiceDto
{
    public Guid Id { get; init; }
    public string InvoiceNumber { get; init; } = string.Empty;
    public DateTimeOffset InvoiceDate { get; init; }
    public decimal TotalAmount { get; init; }
    public Guid CustomerId { get; init; }
    public string? CustomerTitle { get; init; }
    public string? CustomerAddress { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public string? CreatedByName { get; init; }
    public DateTimeOffset? LastModifiedAt { get; init; }
    public string? LastModifiedByName { get; init; }
    public List<InvoiceLineDto> InvoiceLines { get; init; } = [];
}
