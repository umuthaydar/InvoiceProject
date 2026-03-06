using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Lookup.Commands.DeleteUnitType;

public sealed record DeleteUnitTypeCommand : ICommand
{
    public required Guid UnitTypeId { get; init; }
}
