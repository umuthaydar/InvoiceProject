using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Common.CQRS;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Invoice;

namespace HInvoice.Application.Features.Customers.Commands.CreateCustomer;

internal sealed class CreateCustomerCommandHandler : ICommandHandler<CreateCustomerCommand, Guid>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerCommandHandler(
        ICustomerRepository customerRepository,
        IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var taxNumberExists = await _customerRepository.AnyAsync(
            x => x.TaxNumber == request.TaxNumber, cancellationToken);
        if (taxNumberExists)
        {
            return Result.Failure<Guid>(Error.Validation(
                "Customer.DuplicateTaxNumber",
                $"'{request.TaxNumber}' vergi numaralı müşteri zaten mevcut."));
        }

        var emailExists = await _customerRepository.AnyAsync(
            x => x.Email == request.Email, cancellationToken);
        if (emailExists)
        {
            return Result.Failure<Guid>(Error.Validation(
                "Customer.DuplicateEmail",
                $"'{request.Email}' e-posta adresiyle kayıtlı müşteri zaten mevcut."));
        }

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            TaxNumber = request.TaxNumber,
            Title = request.Title,
            Address = request.Address,
            Email = request.Email
        };

        await _customerRepository.AddAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(customer.Id);
    }
}
