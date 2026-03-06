using FluentValidation;

namespace HInvoice.Application.Features.Lookup.Commands.DeleteCurrency;

public sealed class DeleteCurrencyCommandValidator : AbstractValidator<DeleteCurrencyCommand>
{
    public DeleteCurrencyCommandValidator()
    {
        RuleFor(x => x.CurrencyId)
            .NotEmpty().WithMessage("Para birimi Id zorunludur.");
    }
}
