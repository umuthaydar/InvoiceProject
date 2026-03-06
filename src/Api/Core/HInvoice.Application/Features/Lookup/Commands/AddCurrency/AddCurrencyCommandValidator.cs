using FluentValidation;

namespace HInvoice.Application.Features.Lookup.Commands.AddCurrency;

public sealed class AddCurrencyCommandValidator : AbstractValidator<AddCurrencyCommand>
{
    public AddCurrencyCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Para birimi kodu zorunludur.")
            .MaximumLength(10).WithMessage("Para birimi kodu en fazla 10 karakter olabilir.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Para birimi adı zorunludur.")
            .MaximumLength(100).WithMessage("Para birimi adı en fazla 100 karakter olabilir.");
    }
}
