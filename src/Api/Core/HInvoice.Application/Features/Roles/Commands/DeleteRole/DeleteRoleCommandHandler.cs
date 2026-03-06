using HInvoice.Application.Abstractions.Services;
using HInvoice.Common.CQRS;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace HInvoice.Application.Features.Roles.Commands.DeleteRole;

internal sealed class DeleteRoleCommandHandler : ICommandHandler<DeleteRoleCommand>
{
    private readonly RoleManager<Role> _roleManager;

    public DeleteRoleCommandHandler(
        RoleManager<Role> roleManager)
    {
        _roleManager = roleManager;
    }

    public async Task<Result> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _roleManager.FindByIdAsync(request.RoleId.ToString());
        
        if (role is null)
        {
            return Result.Failure(Error.NotFound(
                "Role.NotFound",
                "Rol bulunamadı."));
        }


        var result = await _roleManager.DeleteAsync(role);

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