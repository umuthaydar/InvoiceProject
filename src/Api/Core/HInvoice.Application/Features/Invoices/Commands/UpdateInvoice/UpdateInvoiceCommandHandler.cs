using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Common.CQRS;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Invoice;

namespace HInvoice.Application.Features.Invoices.Commands.UpdateInvoice;

internal sealed class UpdateInvoiceCommandHandler : ICommandHandler<UpdateInvoiceCommand>
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly ILookupRepository _lookupRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateInvoiceCommandHandler(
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

    public async Task<Result> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _invoiceRepository.GetByIdWithLinesAsync(request.InvoiceId, cancellationToken);
        if (invoice is null)
            return Result.Failure(Error.NotFound("Invoice.NotFound", "Fatura bulunamadı."));

        if (!await _customerRepository.AnyAsync(x => x.Id == request.CustomerId, cancellationToken))
            return Result.Failure(Error.NotFound("Customer.NotFound", "Müşteri bulunamadı."));

        if (await _invoiceRepository.AnyAsync(x => x.InvoiceNumber == request.InvoiceNumber && x.Id != request.InvoiceId, cancellationToken))
            return Result.Failure(Error.Validation("Invoice.DuplicateNumber", "Fatura numarası kullanımda."));

        var allCurrencies = await _lookupRepository.GetCurrenciesAsync(cancellationToken);
        var allUnitTypes = await _lookupRepository.GetUnitTypesAsync(cancellationToken);

        var requestLineIds = request.InvoiceLines.Where(x => x.Id.HasValue).Select(x => x.Id!.Value).ToList();
        var linesToRemove = invoice.InvoiceLines.Where(x => !requestLineIds.Contains(x.Id)).ToList();
        foreach (var line in linesToRemove)
        {
            invoice.InvoiceLines.Remove(line);
        }

        decimal totalAmount = 0;
        foreach (var lineReq in request.InvoiceLines)
        {
            if (!allCurrencies.Any(c => c.Id == lineReq.CurrencyId))
                return Result.Failure(Error.NotFound("Lookup.CurrencyNotFound", "Geçersiz para birimi."));

            if (!allUnitTypes.Any(u => u.Id == lineReq.UnitTypeId))
                return Result.Failure(Error.NotFound("Lookup.UnitTypeNotFound", "Geçersiz birim tipi."));

            var lineTotal = lineReq.Quantity * lineReq.UnitPrice;
            totalAmount += lineTotal;

            if (lineReq.Id.HasValue) 
            {
                var existingLine = invoice.InvoiceLines.FirstOrDefault(x => x.Id == lineReq.Id.Value);
                if (existingLine != null)
                {
                    existingLine.ItemName = lineReq.ItemName;
                    existingLine.Description = lineReq.Description;
                    existingLine.Quantity = lineReq.Quantity;
                    existingLine.UnitPrice = lineReq.UnitPrice;
                    existingLine.UnitTypeId = lineReq.UnitTypeId;
                    existingLine.CurrencyId = lineReq.CurrencyId;
                }
            }
            else 
            {
                invoice.InvoiceLines.Add(new InvoiceLine
                {
                    Id = Guid.NewGuid(),
                    ItemName = lineReq.ItemName,
                    Description = lineReq.Description,
                    Quantity = lineReq.Quantity,
                    UnitPrice = lineReq.UnitPrice,
                    UnitTypeId = lineReq.UnitTypeId,
                    CurrencyId = lineReq.CurrencyId
                });
            }
        }

        invoice.InvoiceNumber = request.InvoiceNumber;
        invoice.InvoiceDate = request.InvoiceDate;
        invoice.CustomerId = request.CustomerId;
        invoice.TotalAmount = totalAmount;

        _invoiceRepository.Update(invoice);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
