using System.Security.Claims;
using HInvoice.Domain.Entities.Identity;

namespace HInvoice.Application.Abstractions.Services;

public interface IJwtService
{
    string GenerateAccessToken(User user, IEnumerable<Claim>? additionalClaims = null);
    
    string GenerateRefreshToken();

    string HashToken(string token);

    TimeSpan GetRefreshTokenExpiration();
}