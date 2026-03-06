using HInvoice.Application.DTOs.Roles;
using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Roles.Queries.GetRolePermissions;

public sealed record GetRolePermissionsQuery : IQuery<List<RolePermissionDto>>
{
    public required Guid RoleId { get; init; }
}
