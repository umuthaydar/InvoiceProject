using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Application.DTOs.Customers;
using HInvoice.Common.CQRS;
using HInvoice.Common.Results;

namespace HInvoice.Application.Features.Customers.Queries.GetCustomerById;

internal sealed class GetCustomerByIdQueryHandler : IQueryHandler<GetCustomerByIdQuery, CustomerDto>
{
    private readonly ICustomerRepository _customerRepository;

    public GetCustomerByIdQueryHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<Result<CustomerDto>> Handle(
        GetCustomerByIdQuery request,
        CancellationToken cancellationToken)
    {
        var customerDto = await _customerRepository.GetCustomerByIdAsync(request.CustomerId, cancellationToken);

        if (customerDto is null)
        {
            return Result.Failure<CustomerDto>(Error.NotFound(
                "Customer.NotFound",
                "Müşteri bulunamadı."));
        }

        return Result.Success(customerDto);
    }
}

