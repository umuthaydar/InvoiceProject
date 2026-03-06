namespace HInvoice.Application.DTOs.Lookup;

public sealed record UnitTypeDto
{
    public Guid Id { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
}
