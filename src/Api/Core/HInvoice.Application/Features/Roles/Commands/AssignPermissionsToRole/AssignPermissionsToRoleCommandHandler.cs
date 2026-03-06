using HInvoice.Common.CQRS;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace HInvoice.Application.Features.Roles.Commands.AssignPermissionsToRole;

internal sealed class AssignPermissionsToRoleCommandHandler : ICommandHandler<AssignPermissionsToRoleCommand>
{
    private readonly RoleManager<Role> _roleManager;
    private readonly IUnitOfWork _unitOfWork;

    public AssignPermissionsToRoleCommandHandler(
        RoleManager<Role> roleManager,
        IUnitOfWork unitOfWork)
    {
        _roleManager = roleManager;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(AssignPermissionsToRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _roleManager.FindByIdAsync(request.RoleId.ToString());
        if (role is null)
            return Result.Failure(Error.NotFound("Role.NotFound", "Rol bulunamadı."));

        var existingClaims = await _roleManager.GetClaimsAsync(role);

        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            foreach (var claim in existingClaims)
            {
                var removeResult = await _roleManager.RemoveClaimAsync(role, claim);
                if (!removeResult.Succeeded)
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return Result.Failure(Error.Failure("Role.RemoveClaimError", "Eski izinler temizlenemedi."));
                }
            }

            foreach (var permission in request.Permissions)
            {
                var addResult = await _roleManager.AddClaimAsync(role, new Claim(permission.ClaimType, permission.ClaimValue));
                if (!addResult.Succeeded)
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return Result.Failure(Error.Failure("Role.AddClaimError", $"'{permission.ClaimValue}' izni eklenemedi."));
                }
            }

            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
