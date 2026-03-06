using HInvoice.Application.Features.Dashboard.Queries.GetDashboardSummary;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HInvoice.API.Controllers;

[Authorize]
[Route("api/dashboard")]
public sealed class DashboardController : BaseApiController
{
    [HttpGet("summary")]
    public async Task<IActionResult> GetDashboardSummary(CancellationToken cancellationToken)
    {
        return HandleResult(await Sender.Send(new GetDashboardSummaryQuery(), cancellationToken));
    } 
}
