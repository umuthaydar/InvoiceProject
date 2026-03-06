using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Auth.Commands.RegisterUser;

public sealed record RegisterUserCommand(
    string Username,
    string FirstName,
    string LastName,
    string Email,
    Guid RoleId,
    string Password
) : ICommand<Guid>;
