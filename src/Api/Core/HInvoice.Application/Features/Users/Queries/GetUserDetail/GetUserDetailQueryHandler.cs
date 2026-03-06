using HInvoice.Application.DTOs.Users;
using HInvoice.Common.CQRS;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HInvoice.Application.Features.Users.Queries.GetUserDetail;

internal sealed class GetUserDetailQueryHandler : IQueryHandler<GetUserDetailQuery, UserProfileDto>
{
    private readonly UserManager<User> _userManager;

    public GetUserDetailQueryHandler(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result<UserProfileDto>> Handle(
        GetUserDetailQuery request, 
        CancellationToken cancellationToken)
    {
        var userDto = await _userManager.Users
            .AsNoTracking()
            .Where(u => u.Id == request.UserId)
            .Select(u => new UserProfileDto
            {
                Id = u.Id,
                UserName = u.UserName ?? string.Empty,
                FirstName = u.FirstName,
                LastName = u.LastName,
                FullName = u.FullName,
                Email = u.Email!,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                CreatedBy = u.CreatedBy,
                LastModifiedAt = u.LastModifiedAt,
                LastModifiedBy = u.LastModifiedBy
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (userDto == null)
        {
            return Result.Failure<UserProfileDto>(Error.NotFound(
                "User.NotFound",
                "Kullanıcı bulunamadı."));
        }

        return Result.Success(userDto);
    }
}