using HInvoice.Application.Features.Customers.Commands.CreateCustomer;
using HInvoice.Application.Features.Customers.Commands.DeleteCustomer;
using HInvoice.Application.Features.Customers.Commands.UpdateCustomer;
using HInvoice.Application.Features.Customers.Queries.GetCustomerById;
using HInvoice.Application.Features.Customers.Queries.GetCustomers;
using HInvoice.Common.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HInvoice.API.Controllers;

[Authorize]
[Route("api/customers")]
public sealed class CustomersController : BaseApiController
{
    [HttpGet]
    [HasPermission(Permissions.Customers.Read)]
    public async Task<IActionResult> GetCustomers(
        [FromQuery] GetCustomersQuery query, 
        CancellationToken cancellationToken)
    {
        return HandleResult(await Sender.Send(query, cancellationToken));
    }

    [HttpGet("{id:guid}", Name = nameof(GetCustomerById))]
    [HasPermission(Permissions.Customers.Read)]
    public async Task<IActionResult> GetCustomerById(Guid id, CancellationToken cancellationToken)
    {
        return HandleResult(await Sender.Send(new GetCustomerByIdQuery { CustomerId = id }, cancellationToken));
    }

    [HttpPost]
    [HasPermission(Permissions.Customers.Create)]
    public async Task<IActionResult> CreateCustomer(CreateCustomerCommand command, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            return HandleResult(result);
        }
        
        return HandleCreated(result, nameof(GetCustomerById), new { id = result.Value });
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permissions.Customers.Update)]
    public async Task<IActionResult> UpdateCustomer(Guid id, UpdateCustomerCommand command, CancellationToken cancellationToken)
    {
        var updatedCommand = command with { CustomerId = id };
        
        return HandleResult(await Sender.Send(updatedCommand, cancellationToken));
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permissions.Customers.Delete)]
    public async Task<IActionResult> DeleteCustomer(Guid id, CancellationToken cancellationToken)
    {
        return HandleResult(await Sender.Send(new DeleteCustomerCommand { CustomerId = id }, cancellationToken));
    }
}
