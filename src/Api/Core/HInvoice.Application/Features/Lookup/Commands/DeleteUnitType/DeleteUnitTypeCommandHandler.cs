using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Common.CQRS;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Results;

namespace HInvoice.Application.Features.Lookup.Commands.DeleteUnitType;

internal sealed class DeleteUnitTypeCommandHandler : ICommandHandler<DeleteUnitTypeCommand>
{
    private readonly ILookupRepository _lookupRepository;
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUnitTypeCommandHandler(
        ILookupRepository lookupRepository, 
        IInvoiceRepository invoiceRepository, 
        IUnitOfWork unitOfWork)
    {
        _lookupRepository = lookupRepository;
        _invoiceRepository = invoiceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteUnitTypeCommand request, CancellationToken cancellationToken)
    {
        var unitType = await _lookupRepository.GetUnitTypeByIdAsync(request.UnitTypeId, cancellationToken);

        if (unitType is null)
            return Result.Failure(Error.NotFound("UnitType.NotFound", "Birim türü bulunamadı."));

        bool isInUse = await _invoiceRepository.AnyInvoiceLineWithUnitTypeAsync(request.UnitTypeId, cancellationToken);
        if (isInUse)
        {
            return Result.Failure(Error.Validation(
                "UnitType.InUse", 
                "Bu birim türü faturalarda kullanıldığı için silinemez. Önce ilgili fatura satırlarını düzenlemelisiniz."));
        }

        _lookupRepository.RemoveUnitType(unitType);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
