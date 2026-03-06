using HInvoice.Application.DTOs.Roles;
using HInvoice.Common.CQRS;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace HInvoice.Application.Features.Roles.Queries.GetRolePermissions;

internal sealed class GetRolePermissionsQueryHandler : IQueryHandler<GetRolePermissionsQuery, List<RolePermissionDto>>
{
    private readonly RoleManager<Role> _roleManager;

    public GetRolePermissionsQueryHandler(RoleManager<Role> roleManager)
    {
        _roleManager = roleManager;
    }

    public async Task<Result<List<RolePermissionDto>>> Handle(
        GetRolePermissionsQuery request,
        CancellationToken cancellationToken)
    {
        var role = await _roleManager.FindByIdAsync(request.RoleId.ToString());
        
        if (role is null)
        {
            return Result.Failure<List<RolePermissionDto>>(Error.NotFound(
                "Role.NotFound",
                "Rol bulunamadı."));
        }

        var roleClaims = await _roleManager.GetClaimsAsync(role);

        var permissions = roleClaims
            .Select(rc => new RolePermissionDto
            {
                ClaimType = rc.Type,
                ClaimValue = rc.Value
            })
            .ToList();

        return Result.Success(permissions);
    }
}