using FluentValidation;

namespace HInvoice.Application.Features.Lookup.Queries.GetCurrencies;

public sealed class GetCurrenciesQueryValidator : AbstractValidator<GetCurrenciesQuery>
{
    public GetCurrenciesQueryValidator()
    {
    }
}
