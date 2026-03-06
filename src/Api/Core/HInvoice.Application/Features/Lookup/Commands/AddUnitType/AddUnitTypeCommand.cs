using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Lookup.Commands.AddUnitType;

public sealed record AddUnitTypeCommand : ICommand<Guid>
{
    public required string Code { get; init; }
    public required string Name { get; init; }
}
