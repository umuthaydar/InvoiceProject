using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Common.CQRS;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Lookup;

namespace HInvoice.Application.Features.Lookup.Commands.AddUnitType;

internal sealed class AddUnitTypeCommandHandler : ICommandHandler<AddUnitTypeCommand, Guid>
{
    private readonly ILookupRepository _lookupRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddUnitTypeCommandHandler(ILookupRepository lookupRepository, IUnitOfWork unitOfWork)
    {
        _lookupRepository = lookupRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(AddUnitTypeCommand request, CancellationToken cancellationToken)
    {
        var codeUpper = request.Code.ToUpperInvariant();

        if (await _lookupRepository.AnyUnitTypeByCodeAsync(codeUpper, cancellationToken))
        {
            return Result.Failure<Guid>(Error.Validation(
                "UnitType.DuplicateCode", 
                $"'{codeUpper}' kodlu birim türü zaten mevcut."));
        }

        var unitType = new UnitType
        {
            Id = Guid.NewGuid(),
            Code = codeUpper,
            Name = request.Name
        };

        await _lookupRepository.AddUnitTypeAsync(unitType, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(unitType.Id);
    }
}
