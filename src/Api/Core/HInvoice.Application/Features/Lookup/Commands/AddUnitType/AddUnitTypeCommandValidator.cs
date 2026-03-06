using FluentValidation;

namespace HInvoice.Application.Features.Lookup.Commands.AddUnitType;

public sealed class AddUnitTypeCommandValidator : AbstractValidator<AddUnitTypeCommand>
{
    public AddUnitTypeCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Birim kodu zorunludur.")
            .MaximumLength(20).WithMessage("Birim kodu en fazla 20 karakter olabilir.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Birim adı zorunludur.")
            .MaximumLength(100).WithMessage("Birim adı en fazla 100 karakter olabilir.");
    }
}
