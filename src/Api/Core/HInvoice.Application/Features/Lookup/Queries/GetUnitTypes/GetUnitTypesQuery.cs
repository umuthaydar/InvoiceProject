using HInvoice.Application.DTOs.Lookup;
using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Lookup.Queries.GetUnitTypes;

public sealed record GetUnitTypesQuery : IQuery<IReadOnlyList<UnitTypeDto>>;
