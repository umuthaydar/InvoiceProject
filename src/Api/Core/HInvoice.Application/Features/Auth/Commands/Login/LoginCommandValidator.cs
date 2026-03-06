using FluentValidation;

namespace HInvoice.Application.Features.Auth.Commands.Login;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {

       RuleFor(x => x.Login)
            .NotEmpty().WithMessage("Login alanı boş olamaz.")
            .Must(IsValidEmailOrUsername)
            .WithMessage("Login must be a valid email or username.");
            

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.");
    }

    private bool IsValidEmailOrUsername(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
            return false;

        bool isEmail = login.Contains("@");

        bool isUsername = !string.IsNullOrWhiteSpace(login) && login.Length >= 3;

        return isEmail || isUsername;
    }
}
