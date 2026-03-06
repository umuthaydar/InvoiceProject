using HInvoice.Application.DTOs.Auth;
using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Auth.Commands.Login;

public sealed record LoginCommand(
    string Login,
    string Password,
    string? IpAddress = null,
    string? UserAgent = null
) : ICommand<AuthTokenResponse>;
