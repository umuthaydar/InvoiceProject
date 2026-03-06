using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Lookup.Commands.AddCurrency;

public sealed record AddCurrencyCommand : ICommand<Guid>
{
    public required string Code { get; init; }
    public required string Name { get; init; }
}
