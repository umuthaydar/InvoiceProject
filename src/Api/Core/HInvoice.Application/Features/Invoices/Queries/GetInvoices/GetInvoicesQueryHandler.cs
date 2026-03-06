using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Common.CQRS;
using HInvoice.Common.Pagination;
using HInvoice.Common.Results;

namespace HInvoice.Application.Features.Invoices.Queries.GetInvoices;

internal sealed class GetInvoicesQueryHandler : IQueryHandler<GetInvoicesQuery, PaginatedList<InvoiceListDto>>
{
    private readonly IInvoiceRepository _invoiceRepository;

    public GetInvoicesQueryHandler(IInvoiceRepository invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task<Result<PaginatedList<InvoiceListDto>>> Handle(
        GetInvoicesQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _invoiceRepository.GetInvoicesAsync(request, cancellationToken);

        return Result.Success(result);
    }
}
