using FluentValidation;

namespace HInvoice.Application.Features.Users.Queries.GetUserDetail;

public sealed class GetUserDetailQueryValidator : AbstractValidator<GetUserDetailQuery>
{
    public GetUserDetailQueryValidator() { }
}
