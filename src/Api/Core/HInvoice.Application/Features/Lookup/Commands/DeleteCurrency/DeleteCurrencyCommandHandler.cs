using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Common.CQRS;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Results;

namespace HInvoice.Application.Features.Lookup.Commands.DeleteCurrency;

internal sealed class DeleteCurrencyCommandHandler : ICommandHandler<DeleteCurrencyCommand>
{
    private readonly ILookupRepository _lookupRepository;
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCurrencyCommandHandler(ILookupRepository lookupRepository, IInvoiceRepository invoiceRepository, IUnitOfWork unitOfWork)
    {
        _lookupRepository = lookupRepository;
        _invoiceRepository = invoiceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteCurrencyCommand request, CancellationToken cancellationToken)
    {
        var currency = await _lookupRepository.GetCurrencyByIdAsync(request.CurrencyId, cancellationToken);

        if (currency is null)
            return Result.Failure(Error.NotFound("Currency.NotFound", "Para birimi bulunamadı."));

        bool isInUse = await _invoiceRepository.AnyInvoiceLineWithCurrencyAsync(request.CurrencyId, cancellationToken);
        if (isInUse)
        {
            return Result.Failure(Error.Validation("Currency.InUse", "Bu para birimi faturalarda kullanıldığı için silinemez. Pasife almayı deneyin."));
        }

        _lookupRepository.RemoveCurrency(currency);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
