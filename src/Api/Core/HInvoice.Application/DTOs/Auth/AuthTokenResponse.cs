namespace HInvoice.Application.DTOs.Auth;

public sealed record AuthTokenResponse
{
    public required string AccessToken { get; init; }
    public required string RefreshToken { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
    public required string TokenType { get; init; } = "Bearer";
}
