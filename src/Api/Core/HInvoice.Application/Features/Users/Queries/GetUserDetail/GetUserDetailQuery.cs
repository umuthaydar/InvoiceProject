using HInvoice.Application.DTOs.Users;
using HInvoice.Common.CQRS;

namespace HInvoice.Application.Features.Users.Queries.GetUserDetail;

public sealed record GetUserDetailQuery : IQuery<UserProfileDto>
{
    public required Guid UserId { get; init; }
}
