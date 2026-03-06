using HInvoice.Application.DTOs.Invoices;
using HInvoice.Application.Features.Invoices.Queries.GetInvoices;
using HInvoice.Common.Pagination;
using HInvoice.Common.Persistence.Repositories;
using HInvoice.Domain.Entities.Invoice;

namespace HInvoice.Application.Abstractions.Repositories;

public interface IInvoiceRepository : IGenericRepository<Invoice, Guid>
{
    Task<Invoice?> GetByIdWithLinesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PaginatedList<InvoiceListDto>> GetInvoicesAsync(GetInvoicesQuery request, CancellationToken cancellationToken = default);
    Task<InvoiceDto?> GetInvoiceByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(int Count, decimal TotalSum)> GetInvoiceStatsAsync(CancellationToken cancellationToken = default);

    Task<bool> AnyInvoiceLineWithCurrencyAsync(Guid currencyId, CancellationToken cancellationToken = default);
    Task<bool> AnyInvoiceLineWithUnitTypeAsync(Guid unitTypeId, CancellationToken cancellationToken = default);
}
