using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Roles.Commands.AssignPermissionsToRole;

public sealed record AssignPermissionsToRoleCommand : ICommand
{
    public required Guid RoleId { get; init; }
    public required List<PermissionAssignment> Permissions { get; init; }
}

public sealed record PermissionAssignment
{
    public required string ClaimType { get; init; }
    public required string ClaimValue { get; init; }
}
