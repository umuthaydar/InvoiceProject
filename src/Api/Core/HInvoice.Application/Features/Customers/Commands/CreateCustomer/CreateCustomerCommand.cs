using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Customers.Commands.CreateCustomer;

public sealed record CreateCustomerCommand : ICommand<Guid>
{
    public required string TaxNumber { get; init; }
    public required string Title { get; init; }
    public string? Address { get; init; }
    public required string Email { get; init; }
}
