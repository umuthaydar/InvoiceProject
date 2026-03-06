using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Common.CQRS;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Results;

namespace HInvoice.Application.Features.Customers.Commands.DeleteCustomer;

internal sealed class DeleteCustomerCommandHandler : ICommandHandler<DeleteCustomerCommand>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCustomerCommandHandler(
        ICustomerRepository customerRepository,
        IInvoiceRepository invoiceRepository,
        IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _invoiceRepository = invoiceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken: cancellationToken);
        if (customer is null)
        {
            return Result.Failure(Error.NotFound("Customer.NotFound", "Müşteri bulunamadı."));
        }

        var hasInvoices = await _invoiceRepository.AnyAsync(
            x => x.CustomerId == request.CustomerId, cancellationToken);
            
        if (hasInvoices)
        {
            return Result.Failure(Error.Validation(
                "Customer.HasInvoices", 
                "Bu müşteriye ait aktif faturalar olduğu için silme işlemi gerçekleştirilemez."));
        }

        _customerRepository.Remove(customer);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
