using HInvoice.Application.Features.Invoices.Commands.CreateInvoice;
using HInvoice.Application.Features.Invoices.Commands.DeleteInvoice;
using HInvoice.Application.Features.Invoices.Commands.UpdateInvoice;
using HInvoice.Application.Features.Invoices.Queries.GetInvoiceById;
using HInvoice.Application.Features.Invoices.Queries.GetInvoices;
using HInvoice.Common.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HInvoice.API.Controllers;

[Authorize]
[Route("api/invoices")]
public sealed class InvoicesController : BaseApiController
{
    [HttpGet]
    [HasPermission(Permissions.Invoices.Read)]
    public async Task<IActionResult> GetInvoices(
        [FromQuery] GetInvoicesQuery query,
        CancellationToken cancellationToken)
    {
        return HandleResult(await Sender.Send(query, cancellationToken));
    }

    [HttpGet("{id:guid}", Name = nameof(GetInvoiceById))]
    [HasPermission(Permissions.Invoices.Read)]
    public async Task<IActionResult> GetInvoiceById(Guid id, CancellationToken cancellationToken)
    {
        return HandleResult(await Sender.Send(new GetInvoiceByIdQuery { InvoiceId = id }, cancellationToken));
    }


    [HttpPost]
    [HasPermission(Permissions.Invoices.Create)]
    public async Task<IActionResult> CreateInvoice(CreateInvoiceCommand command, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            return HandleResult(result);
        }

        return HandleCreated(result, nameof(GetInvoiceById), new { id = result.Value });
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permissions.Invoices.Update)]
    public async Task<IActionResult> UpdateInvoice(Guid id, UpdateInvoiceCommand command, CancellationToken cancellationToken)
    {
        var updatedCommand = command with { InvoiceId = id };

        return HandleResult(await Sender.Send(updatedCommand, cancellationToken));
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permissions.Invoices.Delete)]
    public async Task<IActionResult> DeleteInvoice(Guid id, CancellationToken cancellationToken)
    {
        return HandleResult(await Sender.Send(new DeleteInvoiceCommand { InvoiceId = id }, cancellationToken));
    }
}
