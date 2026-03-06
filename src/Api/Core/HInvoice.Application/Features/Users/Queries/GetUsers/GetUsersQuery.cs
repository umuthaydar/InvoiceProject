using HInvoice.Application.DTOs.Users;
using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Users.Queries.GetUsers;

public sealed record GetUsersQuery : BaseListQuery<UserDto>
{
}
