using HInvoice.Application.DTOs.Users;
using HInvoice.Application.Features.Auth.Commands.RegisterUser;
using HInvoice.Application.Features.Users.Commands.ToggleUserStatusInternal;
using HInvoice.Application.Features.Users.Commands.UpdateUserProfile;
using HInvoice.Application.Features.Users.Queries.GetUserDetail;
using HInvoice.Application.Features.Users.Queries.GetUsers;
using HInvoice.Common.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HInvoice.API.Controllers;

[Authorize]
[Route("api/users")]
public sealed class UsersController : BaseApiController
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterUserCommand command, CancellationToken cancellationToken) 
    {        
        var result = await Sender.Send(command, cancellationToken);
        if (!result.IsSuccess)
        {
            return HandleResult(result);
        }
        return HandleCreated(result, nameof(GetUserDetail), new { id = result.Value });
    }

    [HttpGet]
    [HasPermission(Permissions.Users.Read)]
    public async Task<IActionResult> GetUsers(CancellationToken cancellationToken) 
    {
        return HandleResult(await Sender.Send(new GetUsersQuery(), cancellationToken));
    }

    [HttpGet("{id:guid}", Name = nameof(GetUserDetail))]
    [HasPermission(Permissions.Users.Read)]
    public async Task<IActionResult> GetUserDetail(Guid id, CancellationToken cancellationToken) 
    {
        return HandleResult(await Sender.Send(new GetUserDetailQuery { UserId = id }, cancellationToken));
    }

    [HttpPut("{id:guid}/profile")]
    [HasPermission(Permissions.Users.Update)]
    public async Task<IActionResult> UpdateProfile(Guid id, UpdateUserProfileCommand command, CancellationToken cancellationToken)
    {
        var updatedCommand = command with { UserId = id };
        return HandleResult(await Sender.Send(updatedCommand, cancellationToken));
    }

    [HttpPut("{id:guid}/status")]
    [HasPermission(Permissions.Users.Update)]
    public async Task<IActionResult> ToggleUserStatus(Guid id, ToggleUserStatusInternalCommand command, CancellationToken cancellationToken)
    {
        var updatedCommand = command with { UserId = id };
        return HandleResult(await Sender.Send(updatedCommand, cancellationToken));
    }
}
