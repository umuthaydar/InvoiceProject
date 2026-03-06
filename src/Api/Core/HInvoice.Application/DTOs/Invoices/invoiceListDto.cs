public sealed record InvoiceListDto
{
    public required Guid Id { get; init; }
    public required string InvoiceNumber { get; init; }
    public DateTimeOffset InvoiceDate { get; init; }
    public decimal TotalAmount { get; init; }
    public required Guid CustomerId { get; init; }
    public string? CustomerTitle { get; init; }
    public string? CurrencyCode { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public string? CreatedByName { get; init; }
    public DateTimeOffset? LastModifiedAt { get; init; }
    public string? LastModifiedByName { get; init; }
}
