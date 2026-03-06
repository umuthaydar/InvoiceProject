using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Customers.Commands.DeleteCustomer;

public sealed record DeleteCustomerCommand : ICommand
{
    public required Guid CustomerId { get; init; }
}
