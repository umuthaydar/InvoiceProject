using HInvoice.Common.CQRS;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace HInvoice.Application.Features.Roles.Commands.UpdateRole;

internal sealed class UpdateRoleCommandHandler : ICommandHandler<UpdateRoleCommand>
{
    private readonly RoleManager<Role> _roleManager;

    public UpdateRoleCommandHandler(RoleManager<Role> roleManager)
    {
        _roleManager = roleManager;
    }

    public async Task<Result> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _roleManager.FindByIdAsync(request.RoleId.ToString());
        if (role is null)
        {
            return Result.Failure(Error.NotFound(
                "Role.NotFound",
                "Rol bulunamadı."));
        }

        if (role.Name != request.Name)
        {
            var existingRole = await _roleManager.FindByNameAsync(request.Name);
            if (existingRole is not null && existingRole.Id != role.Id)
            {
                return Result.Failure(Error.Validation(
                    "Role.DuplicateName",
                    $"'{request.Name}' isimli başka bir rol zaten mevcut."));
            }
            
            role.Name = request.Name;
        }


        var result = await _roleManager.UpdateAsync(role);

        if (!result.Succeeded)
        {
            var firstError = result.Errors.First();
            return Result.Failure(Error.Failure(
                firstError.Code,
                firstError.Description));
        }

        return Result.Success();
    }
}