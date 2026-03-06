using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Application.DTOs.Customers;
using HInvoice.Application.Features.Customers.Queries.GetCustomers;
using HInvoice.Common.Pagination;
using HInvoice.Common.Persistence.Repositories;
using HInvoice.Domain.Entities.Invoice;
using HInvoice.Persistence.Persistence;
using Microsoft.EntityFrameworkCore;

public class CustomerRepository : GenericRepository<Customer, Guid>, ICustomerRepository
{
    private readonly HInvoiceDbContext _dbContext;

    public CustomerRepository(HInvoiceDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CustomerDto?> GetCustomerByIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<Customer>()
            .AsNoTracking()
            .Where(c => c.Id == customerId)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                TaxNumber = c.TaxNumber,
                Title = c.Title,
                Address = c.Address,
                Email = c.Email,
                CreatedAt = c.CreatedAt,
                CreatedByName = _dbContext.Users
                    .Where(u => u.Id == c.CreatedBy)
                    .Select(u => u.FirstName + " " + u.LastName)
                    .FirstOrDefault() ?? "Sistem",
                LastModifiedAt = c.LastModifiedAt,
                LastModifiedByName = _dbContext.Users
                    .Where(u => u.Id == c.LastModifiedBy)
                    .Select(u => u.FirstName + " " + u.LastName)
                    .FirstOrDefault() ?? "Sistem"
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PaginatedList<CustomerListDto>> GetCustomersAsync(
    GetCustomersQuery request,
    CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Set<Customer>()
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.SearchText))
        {
            query = query.Where(c =>
                c.Title.Contains(request.SearchText) ||
                c.TaxNumber.Contains(request.SearchText));
        }

        var projectedQuery = query
            .OrderBy(c => c.Title)
            .Select(c => new CustomerListDto
            {
                Id = c.Id,
                TaxNumber = c.TaxNumber,
                Title = c.Title,
                Address = c.Address,
                Email = c.Email,
                CreatedAt = c.CreatedAt,
                CreatedByName = _dbContext.Users
                    .Where(u => u.Id == c.CreatedBy)
                    .Select(u => u.FirstName + " " + u.LastName)
                    .FirstOrDefault() ?? "Sistem",
                LastModifiedAt = c.LastModifiedAt,
                LastModifiedByName = _dbContext.Users
                    .Where(u => u.Id == c.LastModifiedBy)
                    .Select(u => u.FirstName + " " + u.LastName)
                    .FirstOrDefault() ?? "Sistem"
            });

        return await PaginatedList<CustomerListDto>.CreateAsync(
            projectedQuery,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }

}