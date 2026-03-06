using HInvoice.Application.DTOs.Roles;
using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Roles.Queries.GetRoleById;

public sealed record GetRoleByIdQuery : IQuery<RoleWithPermissionsDto>
{
    public required Guid RoleId { get; init; }
}
