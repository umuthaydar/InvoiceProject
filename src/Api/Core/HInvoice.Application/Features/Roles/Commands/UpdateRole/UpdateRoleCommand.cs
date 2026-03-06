using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Roles.Commands.UpdateRole;

public sealed record UpdateRoleCommand : ICommand
{
    public required Guid RoleId { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
}
