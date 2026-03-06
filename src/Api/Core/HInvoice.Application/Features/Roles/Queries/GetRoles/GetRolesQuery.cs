using HInvoice.Application.DTOs.Roles;
using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Roles.Queries.GetRoles;

public sealed record GetRolesQuery : BaseListQuery<RoleWithPermissionsDto>;
