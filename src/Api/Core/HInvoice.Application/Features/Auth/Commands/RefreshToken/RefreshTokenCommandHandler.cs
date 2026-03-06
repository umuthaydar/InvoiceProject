using System.Security.Claims;
using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Application.Abstractions.Services;
using HInvoice.Application.DTOs.Auth;
using HInvoice.Common.CQRS;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace HInvoice.Application.Features.Auth.Commands.RefreshToken;

internal sealed class RefreshTokenCommandHandler : ICommandHandler<RefreshTokenCommand, AuthTokenResponse>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly UserManager<User> _userManager;
    private readonly IJwtService _jwtService;
    private readonly IUnitOfWork _unitOfWork;

    public RefreshTokenCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        UserManager<User> userManager,
        IJwtService jwtService,
        IUnitOfWork unitOfWork)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _userManager = userManager;
        _jwtService = jwtService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AuthTokenResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = _jwtService.HashToken(request.RefreshToken);

        var existingToken = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);
        if (existingToken is null)
            return Result.Failure<AuthTokenResponse>(Error.Unauthorized("Auth.InvalidRefreshToken", "Geçersiz jeton."));

        if (existingToken.IsRevoked)
        {
            await _refreshTokenRepository.RevokeFamilyAsync(existingToken.TokenFamily, request.IpAddress ?? "Unknown", cancellationToken: cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Failure<AuthTokenResponse>(Error.Unauthorized("Auth.SecurityBreach", "Güvenlik ihlali tespit edildi. Tüm oturumlar sonlandırıldı."));
        }

        if (existingToken.IsExpired)
            return Result.Failure<AuthTokenResponse>(Error.Unauthorized("Auth.ExpiredToken", "Jeton süresi dolmuş."));

        var user = await _userManager.FindByIdAsync(existingToken.UserId.ToString());
        if (user is null || !user.IsActive)
            return Result.Failure<AuthTokenResponse>(Error.Unauthorized("Auth.UserNotFound", "Kullanıcı bulunamadı veya pasif."));

        var result = await RotateTokensAsync(user, existingToken, request, cancellationToken);
        
        return Result.Success(result);
    }

    private async Task<AuthTokenResponse> RotateTokensAsync(
        User user, 
        Domain.Entities.Identity.RefreshToken existingToken, 
        RefreshTokenCommand request, 
        CancellationToken cancellationToken)
    {
        var newRefreshTokenValue = _jwtService.GenerateRefreshToken();
        var newRefreshTokenHash = _jwtService.HashToken(newRefreshTokenValue);

        var newRefreshToken = existingToken.Rotate(
            newRefreshTokenHash,
            request.IpAddress ?? "Unknown",
            request.UserAgent,
            DateTimeOffset.UtcNow.Add(_jwtService.GetRefreshTokenExpiration()));

        _refreshTokenRepository.Update(existingToken);
        await _refreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var roles = await _userManager.GetRolesAsync(user);
        var roleClaims = roles.Select(r => new Claim(ClaimTypes.Role, r));
        var accessToken = _jwtService.GenerateAccessToken(user, roleClaims);

        return new AuthTokenResponse
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshTokenValue,
            ExpiresAt = newRefreshToken.ExpiresAt,
            TokenType = "Bearer"
        };
    }
}
