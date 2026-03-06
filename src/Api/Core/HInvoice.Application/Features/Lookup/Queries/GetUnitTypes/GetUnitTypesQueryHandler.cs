using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Application.DTOs.Lookup;
using HInvoice.Common.CQRS;
using HInvoice.Common.Results;

namespace HInvoice.Application.Features.Lookup.Queries.GetUnitTypes;

internal sealed class GetUnitTypesQueryHandler : IQueryHandler<GetUnitTypesQuery, IReadOnlyList<UnitTypeDto>>
{
    private readonly ILookupRepository _lookupRepository;

    public GetUnitTypesQueryHandler(ILookupRepository lookupRepository)
    {
        _lookupRepository = lookupRepository;
    }

    public async Task<Result<IReadOnlyList<UnitTypeDto>>> Handle(
        GetUnitTypesQuery request,
        CancellationToken cancellationToken)
    {
        var unitTypes = await _lookupRepository.GetUnitTypesAsync(cancellationToken);

        var result = unitTypes
            .OrderBy(u => u.Code)
            .Select(u => new UnitTypeDto
            {
                Id = u.Id,
                Code = u.Code,
                Name = u.Name
            })
            .ToList();

        return Result.Success<IReadOnlyList<UnitTypeDto>>(result);
    }
}
