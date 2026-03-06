using FluentValidation;

namespace HInvoice.Application.Features.Auth.Commands.RegisterUser;

public sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        
        RuleFor(x => x.Username)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(50)
            .Matches(@"^[a-zA-Z0-9._]+$").WithMessage("Kullanıcı adı sadece harf, rakam, nokta ve alt çizgi içerebilir.");

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.RoleId)
            .NotEmpty()
            .Must(roleId => roleId != Guid.Empty).WithMessage("Geçerli bir rol ID'si sağlanmalıdır.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches(@"[A-Z]").WithMessage("En az bir büyük harf.")
            .Matches(@"[a-z]").WithMessage("En az bir küçük harf.")
            .Matches(@"[0-9]").WithMessage("En az bir rakam.")
            .Matches(@"[\W_]").WithMessage("En az bir özel karakter.");
    }
}
