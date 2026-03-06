using Microsoft.EntityFrameworkCore;
using HInvoice.Application.DTOs.Roles;
using HInvoice.Common.CQRS;
using HInvoice.Common.Results;
using HInvoice.Common.Pagination;
using HInvoice.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace HInvoice.Application.Features.Roles.Queries.GetRoles;

internal sealed class GetRolesQueryHandler : IQueryHandler<GetRolesQuery, PaginatedList<RoleWithPermissionsDto>>
{
    private readonly RoleManager<Role> _roleManager;

    public GetRolesQueryHandler(RoleManager<Role> roleManager)
    {
        _roleManager = roleManager;
    }

    public async Task<Result<PaginatedList<RoleWithPermissionsDto>>> Handle(
        GetRolesQuery request,
        CancellationToken cancellationToken)
    {
        var query = _roleManager.Roles.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.SearchText))
        {
            query = query.Where(r => r.Name!.Contains(request.SearchText));
        }

        var projectedQuery = query
            .OrderBy(r => r.Name)
            .Select(role => new RoleWithPermissionsDto
            {
                Id = role.Id,
                Name = role.Name!,
                Permissions = role.RoleClaims.Select(rc => new RolePermissionDto
                {
                    ClaimType = rc.ClaimType,
                    ClaimValue = rc.ClaimValue
                }).ToList()
            });

        var result = await PaginatedList<RoleWithPermissionsDto>.CreateAsync(
            projectedQuery, 
            request.PageNumber, 
            request.PageSize, 
            cancellationToken);

        return Result.Success(result);
    }
}
