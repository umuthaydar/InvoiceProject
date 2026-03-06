using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Customers.Commands.UpdateCustomer;

public sealed record UpdateCustomerCommand : ICommand
{
    public Guid CustomerId { get; init; }
    public required string TaxNumber { get; init; }
    public required string Title { get; init; }
    public string? Address { get; init; }
    public required string Email { get; init; }
}
