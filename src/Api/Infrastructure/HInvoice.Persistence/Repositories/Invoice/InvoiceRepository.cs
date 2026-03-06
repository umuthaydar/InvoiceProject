using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Application.DTOs.Invoices;
using HInvoice.Application.Features.Invoices.Queries.GetInvoices;
using HInvoice.Common.Pagination;
using HInvoice.Common.Persistence.Repositories;
using HInvoice.Persistence.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HInvoice.Persistence.Repositories.Invoice;

public class InvoiceRepository : GenericRepository<HInvoice.Domain.Entities.Invoice.Invoice, Guid>, IInvoiceRepository
{
    private readonly HInvoiceDbContext _context;

    public InvoiceRepository(HInvoiceDbContext dbContext) : base(dbContext)
    {
        _context = dbContext;
    }

    public async Task<Domain.Entities.Invoice.Invoice?> GetByIdWithLinesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Invoices
            .Include(i => i.InvoiceLines)
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<PaginatedList<InvoiceListDto>> GetInvoicesAsync(
        GetInvoicesQuery request,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Invoices
        .AsNoTracking();
        
        if (!string.IsNullOrWhiteSpace(request.SearchText))
        {
            query = query.Where(i =>
                i.InvoiceNumber.Contains(request.SearchText) ||
                i.Customer.Title.Contains(request.SearchText));
        }

        if (request.CustomerId.HasValue)
            query = query.Where(x => x.CustomerId == request.CustomerId.Value);

        if (request.FromDate.HasValue)
            query = query.Where(x => x.InvoiceDate >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            query = query.Where(x => x.InvoiceDate <= request.ToDate.Value);

        var projectedQuery = query
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new InvoiceListDto
            {
                Id = i.Id,
                InvoiceNumber = i.InvoiceNumber,
                InvoiceDate = i.InvoiceDate,
                TotalAmount = i.TotalAmount,
                CustomerId = i.CustomerId,
                CustomerTitle = i.Customer.Title,
                CurrencyCode = i.InvoiceLines.Select(l => l.Currency.Code).FirstOrDefault() ?? "",
                CreatedAt = i.CreatedAt,
                CreatedByName = _context.Users
                    .Where(u => u.Id == i.CreatedBy)
                    .Select(u => u.FirstName + " " + u.LastName)
                    .FirstOrDefault() ?? "Sistem",
                LastModifiedAt = i.LastModifiedAt,
                LastModifiedByName = _context.Users
                    .Where(u => u.Id == i.LastModifiedBy)
                    .Select(u => u.FirstName + " " + u.LastName)
                    .FirstOrDefault() ?? ""
            });

        return await PaginatedList<InvoiceListDto>.CreateAsync(
            projectedQuery,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }

    public async Task<(int Count, decimal TotalSum)> GetInvoiceStatsAsync(CancellationToken cancellationToken = default)
    {
        var stats = await _context.Invoices
            .AsNoTracking()
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Count = g.Count(),
                Sum = g.Sum(i => i.TotalAmount)
            })
            .FirstOrDefaultAsync(cancellationToken);

        return (stats?.Count ?? 0, stats?.Sum ?? 0);
    }

    public async Task<InvoiceDto?> GetInvoiceByIdAsync(Guid invoiceId, CancellationToken ct)
    {
        return await _context.Invoices
            .AsNoTracking()
            .Where(x => x.Id == invoiceId)
            .Select(i => new InvoiceDto
            {
                Id = i.Id,
                InvoiceNumber = i.InvoiceNumber,
                InvoiceDate = i.InvoiceDate,
                TotalAmount = i.TotalAmount,
                CustomerId = i.CustomerId,
                CustomerTitle = i.Customer.Title,
                CustomerAddress = i.Customer.Address,
                CreatedAt = i.CreatedAt,
                CreatedByName = _context.Users
                    .Where(u => u.Id == i.CreatedBy)
                    .Select(u => u.FirstName + " " + u.LastName)
                    .FirstOrDefault() ?? "Sistem",
                LastModifiedAt = i.LastModifiedAt,
                LastModifiedByName = _context.Users
                    .Where(u => u.Id == i.LastModifiedBy)
                    .Select(u => u.FirstName + " " + u.LastName)
                    .FirstOrDefault() ?? "Sistem",
                InvoiceLines = i.InvoiceLines.Select(l => new InvoiceLineDto
                {
                    Id = l.Id,
                    ItemName = l.ItemName,
                    Description = l.Description,
                    Quantity = l.Quantity,
                    UnitPrice = l.UnitPrice,
                    UnitTypeName = l.UnitType.Name,
                    CurrencyCode = l.Currency.Code,
                    CurrencyId = l.CurrencyId,
                    UnitTypeId = l.UnitTypeId
                }).ToList()
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<bool> AnyInvoiceLineWithCurrencyAsync(Guid currencyId, CancellationToken cancellationToken = default)
    {
        return await _context.InvoiceLines.AnyAsync(l => l.CurrencyId == currencyId, cancellationToken);
    }

    public async Task<bool> AnyInvoiceLineWithUnitTypeAsync(Guid unitTypeId, CancellationToken cancellationToken = default)
    {
        return await _context.InvoiceLines.AnyAsync(l => l.UnitTypeId == unitTypeId, cancellationToken);
    }
}
