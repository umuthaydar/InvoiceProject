using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Common.CQRS;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Results;

namespace HInvoice.Application.Features.Customers.Commands.UpdateCustomer;

internal sealed class UpdateCustomerCommandHandler : ICommandHandler<UpdateCustomerCommand>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCustomerCommandHandler(
        ICustomerRepository customerRepository,
        IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, enableTracking: true, cancellationToken: cancellationToken);
        if (customer is null)
        {
            return Result.Failure(Error.NotFound(
                "Customer.NotFound",
                "Müşteri bulunamadı."));
        }

        if (customer.TaxNumber != request.TaxNumber)
        {
            var duplicateTaxNumber = await _customerRepository.AnyAsync(
                x => x.TaxNumber == request.TaxNumber && x.Id != request.CustomerId,
                cancellationToken);
            if (duplicateTaxNumber)
            {
                return Result.Failure(Error.Validation(
                    "Customer.DuplicateTaxNumber",
                    $"'{request.TaxNumber}' vergi numaralı müşteri zaten mevcut."));
            }
        }

        if (customer.Email != request.Email)
        {
            var duplicateEmail = await _customerRepository.AnyAsync(
                x => x.Email == request.Email && x.Id != request.CustomerId,
                cancellationToken);
            if (duplicateEmail)
            {
                return Result.Failure(Error.Validation(
                    "Customer.DuplicateEmail",
                    $"'{request.Email}' e-posta adresiyle kayıtlı müşteri zaten mevcut."));
            }
        }

        customer.TaxNumber = request.TaxNumber;
        customer.Title = request.Title;
        customer.Address = request.Address;
        customer.Email = request.Email;

        _customerRepository.Update(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
