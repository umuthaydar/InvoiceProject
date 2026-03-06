using HInvoice.Application.DTOs.Dashboard;
using HInvoice.Domain.Entities.Lookup;

namespace HInvoice.Application.Abstractions.Repositories;

public interface ILookupRepository
{
    Task<IReadOnlyList<Currency>> GetCurrenciesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UnitType>> GetUnitTypesAsync(CancellationToken cancellationToken = default);

    Task AddCurrencyAsync(Currency currency, CancellationToken cancellationToken = default);
    Task AddUnitTypeAsync(UnitType unitType, CancellationToken cancellationToken = default);

    void RemoveCurrency(Currency currency);
    void RemoveUnitType(UnitType unitType);

    Task<bool> CurrencyExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> UnitTypeExistsAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> AnyCurrencyByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<bool> AnyUnitTypeByCodeAsync(string code, CancellationToken cancellationToken = default);

    Task<Currency?> GetCurrencyByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UnitType?> GetUnitTypeByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<List<RevenueDetail>> GetRevenueStatsByCurrencyAsync(CancellationToken cancellationToken = default);
}