using FluentValidation;

namespace HInvoice.Application.Features.Customers.Commands.CreateCustomer;

public sealed class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.TaxNumber)
            .NotEmpty().WithMessage("Vergi numarası zorunludur.")
            .Must(x => x.Length == 10 || x.Length == 11)
            .WithMessage("Vergi numarası 10 (VKN) veya 11 (TCKN) haneli olmalıdır.")
            .Matches(@"^[0-9]*$").WithMessage("Vergi numarası sadece rakamlardan oluşmalıdır.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Müşteri ünvanı zorunludur.")
            .MinimumLength(3).WithMessage("Müşteri ünvanı çok kısa.")
            .MaximumLength(300);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);
            
        RuleFor(x => x.Address)
            .MaximumLength(500);
    }
}
