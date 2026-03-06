using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Lookup.Commands.DeleteCurrency;

public sealed record DeleteCurrencyCommand : ICommand
{
    public required Guid CurrencyId { get; init; }
}
