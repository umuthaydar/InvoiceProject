using HInvoice.Application.DTOs.Users;
using HInvoice.Common.CQRS;
using HInvoice.Common.Pagination;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HInvoice.Application.Features.Users.Queries.GetUsers;

internal sealed class GetUsersQueryHandler : IQueryHandler<GetUsersQuery, PaginatedList<UserDto>>
{
    private readonly UserManager<User> _userManager;

    public GetUsersQueryHandler(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result<PaginatedList<UserDto>>> Handle(
        GetUsersQuery request, 
        CancellationToken cancellationToken)
    {
        var query = _userManager.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.SearchText))
        {
            var search = request.SearchText.ToLower();
            query = query.Where(u => 
                u.FirstName.ToLower().Contains(search) || 
                u.LastName.ToLower().Contains(search) || 
                u.UserName!.ToLower().Contains(search) ||
                u.Email!.ToLower().Contains(search));
        }

        var projectedQuery = query
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new UserDto
            {
                UserId = u.Id,
                UserName = u.UserName ?? string.Empty,
                FirstName = u.FirstName,
                LastName = u.LastName,
                FullName = u.FullName,
                Email = u.Email!,
                IsActive = u.IsActive,
                SystemGenerated = u.SystemGenerated,
                
                RoleId = u.UserRoles.Select(ur => ur.RoleId).FirstOrDefault(),
                
                CreatedAt = u.CreatedAt,
                CreatedBy = u.CreatedBy,
                LastModifiedAt = u.LastModifiedAt,
                LastModifiedBy = u.LastModifiedBy
            });

        var result = await PaginatedList<UserDto>.CreateAsync(
            projectedQuery, 
            request.PageNumber, 
            request.PageSize, 
            cancellationToken);

        return Result.Success(result);
    }
}
