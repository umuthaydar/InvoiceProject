using FluentValidation;

namespace HInvoice.Application.Features.Roles.Commands.AssignPermissionsToRole;

public sealed class AssignPermissionsToRoleCommandValidator : AbstractValidator<AssignPermissionsToRoleCommand>
{
    public AssignPermissionsToRoleCommandValidator()
    {
        RuleFor(x => x.RoleId)
            .NotEmpty()
            .WithMessage("Role ID is required.");

        RuleFor(x => x.Permissions)
            .NotNull()
            .WithMessage("Permissions list cannot be null.");

        RuleForEach(x => x.Permissions)
            .ChildRules(permission =>
            {
                permission.RuleFor(p => p.ClaimType)
                    .NotEmpty()
                    .WithMessage("Claim type is required.")
                    .MaximumLength(256)
                    .WithMessage("Claim type cannot exceed 256 characters.");

                permission.RuleFor(p => p.ClaimValue)
                    .NotEmpty()
                    .WithMessage("Claim value is required.")
                    .MaximumLength(256)
                    .WithMessage("Claim value cannot exceed 256 characters.");
            });
    }
}
