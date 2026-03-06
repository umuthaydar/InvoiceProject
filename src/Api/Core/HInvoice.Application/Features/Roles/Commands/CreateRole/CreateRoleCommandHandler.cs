using HInvoice.Common.CQRS;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace HInvoice.Application.Features.Roles.Commands.CreateRole;

internal sealed class CreateRoleCommandHandler : ICommandHandler<CreateRoleCommand, Guid>
{
    private readonly RoleManager<Role> _roleManager;

    public CreateRoleCommandHandler(RoleManager<Role> roleManager)
    {
        _roleManager = roleManager;
    }

    public async Task<Result<Guid>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var roleExists = await _roleManager.RoleExistsAsync(request.Name);

        if (roleExists)
        {
            return Result.Failure<Guid>(Error.Validation(
                "Role.DuplicateName",
                $"'{request.Name}' isimli rol zaten mevcut."));
        }

        var role = new Role
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
        };

        var result = await _roleManager.CreateAsync(role);

        if (!result.Succeeded)
        {
            var firstError = result.Errors.First();
            return Result.Failure<Guid>(Error.Failure(
                firstError.Code,
                firstError.Description));
        }

        return Result.Success(role.Id);
    }
}