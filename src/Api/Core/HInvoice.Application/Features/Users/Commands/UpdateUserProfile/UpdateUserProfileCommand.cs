
using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Users.Commands.UpdateUserProfile;

public sealed record UpdateUserProfileCommand : ICommand
{
    public Guid UserId { get; init; }
    public required string UserName { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Email { get; init; }
    public required Guid RoleId { get; init; }
}
