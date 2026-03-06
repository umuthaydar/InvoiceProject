using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Common.CQRS;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Lookup;

namespace HInvoice.Application.Features.Lookup.Commands.AddCurrency;

internal sealed class AddCurrencyCommandHandler : ICommandHandler<AddCurrencyCommand, Guid>
{
    private readonly ILookupRepository _lookupRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddCurrencyCommandHandler(ILookupRepository lookupRepository, IUnitOfWork unitOfWork)
    {
        _lookupRepository = lookupRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(AddCurrencyCommand request, CancellationToken cancellationToken)
    {
        var codeUpper = request.Code.ToUpperInvariant();

        if (await _lookupRepository.AnyCurrencyByCodeAsync(codeUpper, cancellationToken))
        {
            return Result.Failure<Guid>(Error.Validation("Currency.DuplicateCode", $"'{codeUpper}' kodlu para birimi zaten mevcut."));
        }

        var currency = new Currency
        {
            Id = Guid.NewGuid(),
            Code = codeUpper,
            Name = request.Name
        };

        await _lookupRepository.AddCurrencyAsync(currency, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(currency.Id);
    }
}
