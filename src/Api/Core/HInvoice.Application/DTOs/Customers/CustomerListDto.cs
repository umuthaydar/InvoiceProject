namespace HInvoice.Application.DTOs.Customers;

public sealed record CustomerListDto
{
    public required Guid Id { get; init; }
    public required string TaxNumber { get; init; }
    public required string Title { get; init; }
    public string? Address { get; init; }
    public required string Email { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public string? CreatedByName { get; init; }
    public DateTimeOffset? LastModifiedAt { get; init; }
    public string? LastModifiedByName { get; init; }
}
