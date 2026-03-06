using HInvoice.Application.DTOs.Customers;
using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Customers.Queries.GetCustomers;

public sealed record GetCustomersQuery : BaseListQuery<CustomerListDto>
{
    public Guid? CustomerId { get; init; }
}
