using HInvoice.Application.DTOs.Customers;
using HInvoice.Application.Features.Customers.Queries.GetCustomers;
using HInvoice.Common.Pagination;
using HInvoice.Common.Persistence.Repositories;
using HInvoice.Domain.Entities.Invoice;

namespace HInvoice.Application.Abstractions.Repositories;

public interface ICustomerRepository : IGenericRepository<Customer, Guid>
{
    Task<CustomerDto?> GetCustomerByIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<PaginatedList<CustomerListDto>> GetCustomersAsync(GetCustomersQuery request,CancellationToken cancellationToken = default);
}
