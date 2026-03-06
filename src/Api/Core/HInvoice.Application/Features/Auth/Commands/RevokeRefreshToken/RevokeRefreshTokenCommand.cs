using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Auth.Commands.RevokeRefreshToken;

public sealed record RevokeRefreshTokenCommand(
    string RefreshToken,
    string? IpAddress = null
) : ICommand;
