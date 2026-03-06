using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Common.CQRS;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Invoice;

namespace HInvoice.Application.Features.Invoices.Commands.CreateInvoice;

internal sealed class CreateInvoiceCommandHandler : ICommandHandler<CreateInvoiceCommand, Guid>
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly ILookupRepository _lookupRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateInvoiceCommandHandler(
        IInvoiceRepository invoiceRepository,
        ICustomerRepository customerRepository,
        ILookupRepository lookupRepository,
        IUnitOfWork unitOfWork)
    {
        _invoiceRepository = invoiceRepository;
        _customerRepository = customerRepository;
        _lookupRepository = lookupRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        if (!await _customerRepository.AnyAsync(x => x.Id == request.CustomerId, cancellationToken))
            return Result.Failure<Guid>(Error.NotFound("Customer.NotFound", "Müşteri bulunamadı."));

        if (await _invoiceRepository.AnyAsync(x => x.InvoiceNumber == request.InvoiceNumber, cancellationToken))
            return Result.Failure<Guid>(Error.Validation("Invoice.DuplicateNumber", "Fatura numarası zaten var."));

        var allCurrencies = await _lookupRepository.GetCurrenciesAsync(cancellationToken);
        var allUnitTypes = await _lookupRepository.GetUnitTypesAsync(cancellationToken);

        var lines = new List<InvoiceLine>();
        decimal totalAmount = 0;

        foreach (var l in request.InvoiceLines)
        {
            if (!allCurrencies.Any(c => c.Id == l.CurrencyId))
                return Result.Failure<Guid>(Error.NotFound("Lookup.CurrencyNotFound", $"Para birimi (ID: {l.CurrencyId}) geçersiz."));

            if (!allUnitTypes.Any(u => u.Id == l.UnitTypeId))
                return Result.Failure<Guid>(Error.NotFound("Lookup.UnitTypeNotFound", $"Birim tipi (ID: {l.UnitTypeId}) geçersiz."));

            var lineTotal = l.Quantity * l.UnitPrice;
            totalAmount += lineTotal;

            lines.Add(new InvoiceLine
            {
                Id = Guid.NewGuid(),
                ItemName = l.ItemName,
                Description = l.Description,
                Quantity = l.Quantity,
                UnitPrice = l.UnitPrice,
                UnitTypeId = l.UnitTypeId,
                CurrencyId = l.CurrencyId
            });
        }

        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            InvoiceNumber = request.InvoiceNumber,
            InvoiceDate = request.InvoiceDate,
            CustomerId = request.CustomerId,
            TotalAmount = totalAmount,
            InvoiceLines = lines
        };

        await _invoiceRepository.AddAsync(invoice, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(invoice.Id);
    }
}
