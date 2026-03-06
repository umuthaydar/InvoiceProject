using System.Security.Claims;
using HInvoice.Common.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.JsonWebTokens;

namespace HInvoice.Persistence.Services;

public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public Guid UserId 
    {
        get
        {
            var userIdString = GetClaimValue(ClaimTypes.NameIdentifier) ?? GetClaimValue(JwtRegisteredClaimNames.Sub);
            return Guid.TryParse(userIdString, out var userId) ? userId : Guid.Empty;
        }
    }

    public string Email => 
        GetClaimValue(ClaimTypes.Email) ?? GetClaimValue(JwtRegisteredClaimNames.Email) ?? string.Empty;

    public string? DisplayName => GetClaimValue("name");

    public IReadOnlyList<string> Roles => 
        User?.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList() ?? [];

    public bool IsInRole(string role) => User?.IsInRole(role) ?? false;

    public string? GetClaimValue(string claimType) => User?.FindFirst(claimType)?.Value;
}