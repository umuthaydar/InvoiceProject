using System.Security.Claims;
using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Application.Abstractions.Services;
using HInvoice.Application.DTOs.Auth;
using HInvoice.Common.CQRS;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace HInvoice.Application.Features.Auth.Commands.Login;

internal sealed class LoginCommandHandler : ICommandHandler<LoginCommand, AuthTokenResponse>
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IJwtService _jwtService;
    private readonly IUnitOfWork _unitOfWork;

    public LoginCommandHandler(
        UserManager<User> userManager,
        RoleManager<Role> roleManager,
        IRefreshTokenRepository refreshTokenRepository,
        IJwtService jwtService,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _refreshTokenRepository = refreshTokenRepository;
        _jwtService = jwtService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AuthTokenResponse>> Handle(LoginCommand request, CancellationToken ct)
    {
        var user = request.Login.Contains("@")
            ? await _userManager.FindByEmailAsync(request.Login)
            : await _userManager.FindByNameAsync(request.Login);

        if (user is null)
            return Result.Failure<AuthTokenResponse>(Error.Unauthorized("Auth.InvalidCredentials", "Geçersiz e-posta veya şifre."));

        var validationResult = await CheckUserStatusAsync(user, request.Password);
        if (validationResult.IsFailure) return Result.Failure<AuthTokenResponse>(validationResult.Error);

        var userClaims = await _userManager.GetClaimsAsync(user);
        var userRoles = await _userManager.GetRolesAsync(user);

        var allClaims = new List<Claim>(userClaims);
        
        foreach (var roleName in userRoles)
        {
            allClaims.Add(new Claim(ClaimTypes.Role, roleName));
            
            var role = await _roleManager.FindByNameAsync(roleName);
            if (role is not null)
            {
                var roleClaims = await _roleManager.GetClaimsAsync(role);
                allClaims.AddRange(roleClaims.Where(c => c.Type == "permission"));
            }
        }

        var tokenResponse = await CreateAuthSessionAsync(user, allClaims, request, ct);

        return Result.Success(tokenResponse);
    }

    private async Task<Result> CheckUserStatusAsync(User user, string password)
    {
        if (await _userManager.IsLockedOutAsync(user))
            return Result.Failure(Error.Forbidden("Auth.AccountLocked", "Hesap kilitli."));

        if (!await _userManager.CheckPasswordAsync(user, password))
        {
            await _userManager.AccessFailedAsync(user);
            return Result.Failure(Error.Unauthorized("Auth.InvalidCredentials", "Geçersiz e-posta veya şifre."));
        }

        if (!user.IsActive)
            return Result.Failure(Error.Forbidden("Auth.UserInactive", "Kullanıcı pasif."));

        await _userManager.ResetAccessFailedCountAsync(user);
        return Result.Success();
    }

    private async Task<AuthTokenResponse> CreateAuthSessionAsync(
        User user,
        IEnumerable<Claim> allClaims,
        LoginCommand request,
        CancellationToken ct)
    {
        var accessToken = _jwtService.GenerateAccessToken(user, allClaims);
        var refreshTokenValue = _jwtService.GenerateRefreshToken();

        var refreshToken = new Domain.Entities.Identity.RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = _jwtService.HashToken(refreshTokenValue),
            TokenFamily = Guid.NewGuid(),
            ExpiresAt = DateTimeOffset.UtcNow.Add(_jwtService.GetRefreshTokenExpiration()),
            CreatedByIp = request.IpAddress ?? "Unknown",
            UserAgent = request.UserAgent
        };

        await _refreshTokenRepository.AddAsync(refreshToken, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new AuthTokenResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenValue,
            ExpiresAt = refreshToken.ExpiresAt,
            TokenType = "Bearer"
        };
    }
}
