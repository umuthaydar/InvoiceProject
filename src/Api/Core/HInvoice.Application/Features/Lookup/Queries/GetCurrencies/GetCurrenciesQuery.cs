using HInvoice.Application.DTOs.Lookup;
using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Lookup.Queries.GetCurrencies;

public sealed record GetCurrenciesQuery : IQuery<IReadOnlyList<CurrencyDto>>;
