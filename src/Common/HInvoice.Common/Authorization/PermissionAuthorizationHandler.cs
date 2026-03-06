using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;

namespace HInvoice.Common.Authorization;

public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly ILogger<PermissionAuthorizationHandler> _logger;

    public const string PermissionClaimType = "permission";

    public PermissionAuthorizationHandler(ILogger<PermissionAuthorizationHandler> logger)
    {
        _logger = logger;
    }

    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            _logger.LogDebug("User is not authenticated, permission check failed for {Permission}", 
                requirement.Permission);
            return Task.CompletedTask;
        }

        var permissions = context.User.Claims
            .Where(c => c.Type == PermissionClaimType)
            .Select(c => c.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (permissions.Contains(requirement.Permission))
        {
            _logger.LogDebug("User has permission {Permission}, authorization succeeded", 
                requirement.Permission);
            context.Succeed(requirement);
        }
        else
        {
            _logger.LogDebug("User does not have permission {Permission}, authorization failed. User permissions: {UserPermissions}", 
                requirement.Permission, 
                string.Join(", ", permissions));
        }

        return Task.CompletedTask;
    }
}
