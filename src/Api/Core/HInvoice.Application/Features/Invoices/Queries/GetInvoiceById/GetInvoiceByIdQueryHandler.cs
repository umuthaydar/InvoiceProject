using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Application.DTOs.Invoices;
using HInvoice.Common.CQRS;
using HInvoice.Common.Results;

namespace HInvoice.Application.Features.Invoices.Queries.GetInvoiceById;

internal sealed class GetInvoiceByIdQueryHandler : IQueryHandler<GetInvoiceByIdQuery, InvoiceDto>
{
    private readonly IInvoiceRepository _invoiceRepository;

    public GetInvoiceByIdQueryHandler(IInvoiceRepository invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task<Result<InvoiceDto>> Handle(
        GetInvoiceByIdQuery request,
        CancellationToken cancellationToken)
    {
        var invoiceDto = await _invoiceRepository.GetInvoiceByIdAsync(request.InvoiceId, cancellationToken);

        if (invoiceDto is null)
        {
            return Result.Failure<InvoiceDto>(Error.NotFound(
                "Invoice.NotFound",
                "Fatura bulunamadı."));
        }

        return Result.Success(invoiceDto);
    }
}
