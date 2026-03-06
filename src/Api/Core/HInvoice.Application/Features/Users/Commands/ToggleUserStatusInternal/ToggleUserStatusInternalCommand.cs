using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Users.Commands.ToggleUserStatusInternal;

public sealed record ToggleUserStatusInternalCommand : ICommand
{
    public Guid UserId { get; init; }
    public required bool IsActive { get; init; }
}
