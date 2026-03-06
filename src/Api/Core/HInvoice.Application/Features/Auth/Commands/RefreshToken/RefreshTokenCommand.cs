using HInvoice.Application.DTOs.Auth;
using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Auth.Commands.RefreshToken;

public sealed record RefreshTokenCommand(
    string RefreshToken,
    string? IpAddress = null,
    string? UserAgent = null
) : ICommand<AuthTokenResponse>;
