using HInvoice.Application.Features.Auth.Commands.Login;
using HInvoice.Application.Features.Auth.Commands.RefreshToken;
using HInvoice.Application.Features.Auth.Commands.RegisterUser;
using HInvoice.Application.Features.Auth.Commands.RevokeRefreshToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HInvoice.API.Controllers;

[Route("api/auth")]
public sealed class AuthController : BaseApiController
{
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetCurrentUser()
    {
        return Ok(new
        {
            Id        = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value,
            Email     = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value,
            FirstName = User.FindFirst(System.Security.Claims.ClaimTypes.GivenName)?.Value,
            LastName  = User.FindFirst(System.Security.Claims.ClaimTypes.Surname)?.Value,
            Roles     = User.Claims.Where(c => c.Type == System.Security.Claims.ClaimTypes.Role).Select(c => c.Value)
        });
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command, cancellationToken);

        return HandleCreated(result, nameof(GetCurrentUser));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginCommand command, CancellationToken cancellationToken)
    {
        return HandleResult(await Sender.Send(command, cancellationToken));
    }

    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        return HandleResult(await Sender.Send(command, cancellationToken));
    }

    [AllowAnonymous]
    [HttpPost("revoke")]
    public async Task<IActionResult> RevokeToken(RevokeRefreshTokenCommand command, CancellationToken cancellationToken)
    {
        return HandleResult(await Sender.Send(command, cancellationToken));
    }
}
