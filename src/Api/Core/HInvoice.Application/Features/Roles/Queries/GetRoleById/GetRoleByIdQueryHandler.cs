using HInvoice.Application.DTOs.Roles;
using HInvoice.Common.CQRS;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HInvoice.Application.Features.Roles.Queries.GetRoleById;

internal sealed class GetRoleByIdQueryHandler : IQueryHandler<GetRoleByIdQuery, RoleWithPermissionsDto>
{
    private readonly RoleManager<Role> _roleManager;

    public GetRoleByIdQueryHandler(RoleManager<Role> roleManager) => _roleManager = roleManager;

    public async Task<Result<RoleWithPermissionsDto>> Handle(GetRoleByIdQuery request, CancellationToken ct)
    {
        var roleDto = await _roleManager.Roles
            .AsNoTracking()
            .Where(r => r.Id == request.RoleId)
            .Select(role => new RoleWithPermissionsDto
            {
                Id = role.Id,
                Name = role.Name!,
                Permissions = role.RoleClaims.Select(rc => new RolePermissionDto
                {
                    ClaimType = rc.ClaimType,
                    ClaimValue = rc.ClaimValue
                }).ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (roleDto is null)
            return Result.Failure<RoleWithPermissionsDto>(Error.NotFound("Role.NotFound", "Rol bulunamadı."));

        return Result.Success(roleDto);
    }
}
