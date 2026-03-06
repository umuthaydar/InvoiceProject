using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Application.DTOs.Dashboard;
using HInvoice.Domain.Entities.Lookup;
using HInvoice.Persistence.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HInvoice.Persistence.Repositories.Lookup;

public class LookupRepository : ILookupRepository
{
    private readonly HInvoiceDbContext _context;
    public LookupRepository(HInvoiceDbContext context)
    {
        _context = context;
    }
    public async Task AddCurrencyAsync(Currency currency, CancellationToken cancellationToken = default)
    {
        await _context.Currencies.AddAsync(currency, cancellationToken);
    }

    public async Task AddUnitTypeAsync(UnitType unitType, CancellationToken cancellationToken = default)
    {
        await _context.UnitTypes.AddAsync(unitType, cancellationToken);
    }

    public async Task<bool> CurrencyExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Currencies.AnyAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Currency>> GetCurrenciesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Currencies
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UnitType>> GetUnitTypesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.UnitTypes
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public void RemoveCurrency(Currency currency)
    {
        _context.Currencies.Remove(currency);
    }

    public void RemoveUnitType(UnitType unitType)
    {
        _context.UnitTypes.Remove(unitType);
    }

    public async Task<bool> UnitTypeExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.UnitTypes.AnyAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<bool> AnyCurrencyByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await _context.Currencies.AnyAsync(x => x.Code == code, cancellationToken);
    }

    public async Task<bool> AnyUnitTypeByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await _context.UnitTypes.AnyAsync(x => x.Code == code, cancellationToken);
    }

    public async Task<Currency?> GetCurrencyByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Currencies.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<UnitType?> GetUnitTypeByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.UnitTypes.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<List<RevenueDetail>> GetRevenueStatsByCurrencyAsync(CancellationToken cancellationToken = default)
    {
        return await _context.InvoiceLines
            .AsNoTracking()
            .GroupBy(i => new { i.Currency.Code, i.Currency.Name })
            .Select(g => new RevenueDetail(
                g.Key.Code,
                g.Key.Name,
                g.Sum(i => i.UnitPrice * i.Quantity),
                g.Count()
            ))
            .ToListAsync(cancellationToken);
    }
}
