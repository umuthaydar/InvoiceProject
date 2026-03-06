using FluentValidation;

namespace HInvoice.Application.Features.Lookup.Queries.GetUnitTypes;

public sealed class GetUnitTypesQueryValidator : AbstractValidator<GetUnitTypesQuery>
{
    public GetUnitTypesQueryValidator()
    {
    }
}
