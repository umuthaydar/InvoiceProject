using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Roles.Commands.DeleteRole;

public sealed record DeleteRoleCommand : ICommand
{
    public required Guid RoleId { get; init; }
}
