using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using HInvoice.Application.Abstractions.Services;
using HInvoice.Domain.Entities.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace HInvoice.Infrastructure.Services;

public class JwtSettings
{
    public required string Key { get; set; }
    public required string Issuer { get; set; }
    public required string Audience { get; set; }
    public int AccessTokenExpirationInMinutes { get; set; } = 15;
    public int RefreshTokenExpirationInDays { get; set; } = 7;
}

public sealed class JwtService : IJwtService
{
    private readonly JwtSettings _jwtSettings;
    private readonly SymmetricSecurityKey _securityKey;
    private readonly SigningCredentials _credentials;

    public JwtService(IOptions<JwtSettings> jwtOptions)
    {
        _jwtSettings = jwtOptions.Value;
        var keyBytes = Encoding.UTF8.GetBytes(_jwtSettings.Key);
        _securityKey = new SymmetricSecurityKey(keyBytes);
        _credentials = new SigningCredentials(_securityKey, SecurityAlgorithms.HmacSha256Signature);
    }

    public string GenerateAccessToken(User user, IEnumerable<Claim>? additionalClaims = null)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Name, user.UserName!),
            new("security_stamp", user.SecurityStamp ?? string.Empty)
        };

        if (additionalClaims is not null)
        {
            claims.AddRange(MapAdditionalClaims(additionalClaims));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationInMinutes),
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = _credentials
        };

        var tokenHandler = new JsonWebTokenHandler();
        return tokenHandler.CreateToken(tokenDescriptor);
    }

    private static IEnumerable<Claim> MapAdditionalClaims(IEnumerable<Claim> claims)
    {
        foreach (var claim in claims)
        {
            var type = claim.Type.ToLower() switch
            {
                "role" or "http://schemas.microsoft.com/ws/2008/06/identity/claims/role" => "role",
                "permission" => "permission",
                _ => claim.Type
            };
            yield return new Claim(type, claim.Value);
        }
    }

    public string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }

    public string HashToken(string token)
    {
        var tokenBytes = Encoding.UTF8.GetBytes(token);
        var hashBytes = SHA256.HashData(tokenBytes);
        return Convert.ToBase64String(hashBytes);
    }

    public TimeSpan GetRefreshTokenExpiration() => 
        TimeSpan.FromDays(_jwtSettings.RefreshTokenExpirationInDays);
}
