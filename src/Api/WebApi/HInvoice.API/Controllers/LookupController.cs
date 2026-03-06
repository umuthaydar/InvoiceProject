using HInvoice.Application.Features.Lookup.Commands.AddCurrency;
using HInvoice.Application.Features.Lookup.Commands.AddUnitType;
using HInvoice.Application.Features.Lookup.Commands.DeleteCurrency;
using HInvoice.Application.Features.Lookup.Commands.DeleteUnitType;
using HInvoice.Application.Features.Lookup.Queries.GetCurrencies;
using HInvoice.Application.Features.Lookup.Queries.GetUnitTypes;
using HInvoice.Common.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HInvoice.API.Controllers;

[Authorize]
[Route("api/lookup")]
public sealed class LookupController : BaseApiController
{
    [HttpGet("currencies", Name = nameof(GetCurrencies))]
    [HasPermission(Permissions.Lookup.Read)]
    public async Task<IActionResult> GetCurrencies(CancellationToken cancellationToken)
    {
        return HandleResult(await Sender.Send(new GetCurrenciesQuery(), cancellationToken));
    }

    [HttpPost("currencies")]
    [HasPermission(Permissions.Lookup.Create)]
    public async Task<IActionResult> AddCurrency(AddCurrencyCommand command, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command, cancellationToken);
        if (!result.IsSuccess)        {
            return HandleResult(result);
        }
        return HandleCreated(result, nameof(GetCurrencies));
    }

    [HttpDelete("currencies/{id:guid}")]
    [HasPermission(Permissions.Lookup.Delete)]
    public async Task<IActionResult> DeleteCurrency(Guid id, CancellationToken cancellationToken)
    {
        return HandleResult(await Sender.Send(new DeleteCurrencyCommand { CurrencyId = id }, cancellationToken));
    }

    [HttpGet("unit-types", Name = nameof(GetUnitTypes))]
    [HasPermission(Permissions.Lookup.Read)]
    public async Task<IActionResult> GetUnitTypes(CancellationToken cancellationToken)
    {
        return HandleResult(await Sender.Send(new GetUnitTypesQuery(), cancellationToken));
    }

    [HttpPost("unit-types")]
    [HasPermission(Permissions.Lookup.Create)]
    public async Task<IActionResult> AddUnitType(AddUnitTypeCommand command, CancellationToken cancellationToken)
    {
        var result = await Sender.Send(command, cancellationToken);
        return HandleCreated(result, nameof(GetUnitTypes));
    }

    [HttpDelete("unit-types/{id:guid}")]
    [HasPermission(Permissions.Lookup.Delete)]
    public async Task<IActionResult> DeleteUnitType(Guid id, CancellationToken cancellationToken)
    {
        return HandleResult(await Sender.Send(new DeleteUnitTypeCommand { UnitTypeId = id }, cancellationToken));
    }
}
