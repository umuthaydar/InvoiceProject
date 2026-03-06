using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Application.DTOs.Dashboard;
using HInvoice.Application.DTOs.Users;
using HInvoice.Common.CQRS;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HInvoice.Application.Features.Dashboard.Queries.GetDashboardSummary;

internal sealed class GetDashboardSummaryQueryHandler : IQueryHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
{
    private readonly ILookupRepository _lookupRepository;
    private readonly ICustomerRepository _customerRepository;

    public GetDashboardSummaryQueryHandler(ILookupRepository lookupRepository, ICustomerRepository customerRepository)
    {
        _lookupRepository = lookupRepository;
        _customerRepository = customerRepository;
    }

   public async Task<Result<DashboardSummaryDto>> Handle(
    GetDashboardSummaryQuery request, 
    CancellationToken cancellationToken)
{
    var totalCustomers = await _customerRepository.CountAsync(null, cancellationToken);

    var revenueStats = await _lookupRepository.GetRevenueStatsByCurrencyAsync(cancellationToken);

    var summary = new DashboardSummaryDto
    {
        TotalCustomers = totalCustomers,
        TotalInvoices = revenueStats.Sum(x => x.InvoiceCount),
        Revenues = revenueStats.Select(x => new RevenueDetailDto(
            x.CurrencyCode, 
            x.CurrencySymbol, 
            x.TotalAmount)).ToList()
    };

    return Result.Success(summary);
}
}
