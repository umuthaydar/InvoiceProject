using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Application.DTOs.Customers;
using HInvoice.Common.CQRS;
using HInvoice.Common.Pagination;
using HInvoice.Common.Results;

namespace HInvoice.Application.Features.Customers.Queries.GetCustomers;

internal sealed class GetCustomersQueryHandler : IQueryHandler<GetCustomersQuery, PaginatedList<CustomerListDto>>
{
    private readonly ICustomerRepository _customerRepository;

    public GetCustomersQueryHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<Result<PaginatedList<CustomerListDto>>> Handle(
        GetCustomersQuery request,
        CancellationToken cancellationToken)
    {
        var paginatedResult = await _customerRepository.GetCustomersAsync(request, cancellationToken);

        return Result.Success(paginatedResult);
    }
}
