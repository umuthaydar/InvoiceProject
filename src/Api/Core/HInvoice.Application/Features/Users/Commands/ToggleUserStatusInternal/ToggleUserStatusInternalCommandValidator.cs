using FluentValidation;

namespace HInvoice.Application.Features.Users.Commands.ToggleUserStatusInternal;

public sealed class ToggleUserStatusInternalCommandValidator : AbstractValidator<ToggleUserStatusInternalCommand>
{
    public ToggleUserStatusInternalCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User ID is required.");
    }
}
