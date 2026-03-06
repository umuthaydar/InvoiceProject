using HInvoice.Application.DTOs.Customers;
using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Customers.Queries.GetCustomerById;

public sealed record GetCustomerByIdQuery : IQuery<CustomerDto>
{
    public required Guid CustomerId { get; init; }
}
