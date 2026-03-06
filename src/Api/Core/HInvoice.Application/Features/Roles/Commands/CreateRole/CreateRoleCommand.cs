using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Roles.Commands.CreateRole;

public sealed record CreateRoleCommand : ICommand<Guid>
{
    public required string Name { get; init; }
    public string? Description { get; init; }
}
