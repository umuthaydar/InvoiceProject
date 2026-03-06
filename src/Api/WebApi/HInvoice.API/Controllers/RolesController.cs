using HInvoice.Application.Features.Roles.Commands.AssignPermissionsToRole;
using HInvoice.Application.Features.Roles.Commands.CreateRole;
using HInvoice.Application.Features.Roles.Commands.DeleteRole;
using HInvoice.Application.Features.Roles.Commands.UpdateRole;
using HInvoice.Application.Features.Roles.Queries.GetRoleById;
using HInvoice.Application.Features.Roles.Queries.GetRolePermissions;
using HInvoice.Application.Features.Roles.Queries.GetRoles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HInvoice.API.Controllers;

[Authorize(Roles = "Admin")]
[Route("api/roles")]
public sealed class RolesController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetRoles([FromQuery] GetRolesQuery query, CancellationToken cancellationToken)
    {
        return HandleResult(await Sender.Send(query, cancellationToken));
    }

    [HttpGet("{id:guid}", Name = nameof(GetRoleById))]
    public async Task<IActionResult> GetRoleById(Guid id, CancellationToken cancellationToken) 
    {
        return HandleResult(await Sender.Send(new GetRoleByIdQuery { RoleId = id }, cancellationToken));
    }

    [HttpGet("{id:guid}/permissions")]
    public async Task<IActionResult> GetRolePermissions(Guid id, CancellationToken cancellationToken) 
    {
        return HandleResult(await Sender.Send(new GetRolePermissionsQuery { RoleId = id }, cancellationToken));
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateRole(CreateRoleCommand command, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command, cancellationToken);
        return HandleCreated(result, nameof(GetRoleById), new { id = result.Value });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateRole(Guid id, UpdateRoleCommand command, CancellationToken cancellationToken)
    {
        var updatedCommand = command with { RoleId = id };
        return HandleResult(await Sender.Send(updatedCommand, cancellationToken));
    }

    [HttpPut("{id:guid}/permissions")]
    public async Task<IActionResult> AssignPermissions(Guid id, AssignPermissionsToRoleCommand command, CancellationToken cancellationToken)
    {
        var updatedCommand = command with { RoleId = id };
        return HandleResult(await Sender.Send(updatedCommand, cancellationToken));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteRole(Guid id, CancellationToken cancellationToken) 
    {
        return HandleResult(await Sender.Send(new DeleteRoleCommand { RoleId = id }, cancellationToken));
    }
}
