using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Application.DTOs.Lookup;
using HInvoice.Common.CQRS;
using HInvoice.Common.Results;

namespace HInvoice.Application.Features.Lookup.Queries.GetCurrencies;

internal sealed class GetCurrenciesQueryHandler : IQueryHandler<GetCurrenciesQuery, IReadOnlyList<CurrencyDto>>
{
    private readonly ILookupRepository _lookupRepository;

    public GetCurrenciesQueryHandler(ILookupRepository lookupRepository)
    {
        _lookupRepository = lookupRepository;
    }

    public async Task<Result<IReadOnlyList<CurrencyDto>>> Handle(
        GetCurrenciesQuery request,
        CancellationToken cancellationToken)
    {
        var currencies = await _lookupRepository.GetCurrenciesAsync(cancellationToken);

        var result = currencies
            .OrderBy(c => c.Code)
            .Select(c => new CurrencyDto
            {
                Id = c.Id,
                Code = c.Code,
                Name = c.Name
            })
            .ToList();

        return Result.Success<IReadOnlyList<CurrencyDto>>(result);
    }
}
