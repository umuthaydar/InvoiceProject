using HInvoice.Application.DTOs.Dashboard;
using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Dashboard.Queries.GetDashboardSummary;

public sealed record GetDashboardSummaryQuery : IQuery<DashboardSummaryDto>
{
}
