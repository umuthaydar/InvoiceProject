using FluentValidation;

namespace HInvoice.Application.Features.Lookup.Commands.DeleteUnitType;

public sealed class DeleteUnitTypeCommandValidator : AbstractValidator<DeleteUnitTypeCommand>
{
    public DeleteUnitTypeCommandValidator()
    {
        RuleFor(x => x.UnitTypeId)
            .NotEmpty().WithMessage("Birim türü Id zorunludur.");
    }
}
