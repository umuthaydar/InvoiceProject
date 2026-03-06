using FluentValidation;

namespace HInvoice.Application.Features.Invoices.Commands.UpdateInvoice;

public sealed class UpdateInvoiceCommandValidator : AbstractValidator<UpdateInvoiceCommand>
{
    public UpdateInvoiceCommandValidator()
    {
        RuleFor(x => x.InvoiceId)
            .NotEmpty().WithMessage("Fatura Id zorunludur.");

        RuleFor(x => x.InvoiceNumber)
            .NotEmpty().WithMessage("Fatura numarası zorunludur.")
            .MaximumLength(50).WithMessage("Fatura numarası en fazla 50 karakter olabilir.");

        RuleFor(x => x.InvoiceDate)
            .NotEmpty().WithMessage("Fatura tarihi zorunludur.");

        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("Müşteri zorunludur.");

         RuleForEach(x => x.InvoiceLines).ChildRules(line =>
        {
            line.RuleFor(l => l.ItemName)
                .NotEmpty().WithMessage("Ürün adı zorunludur.")
                .MaximumLength(200).WithMessage("Ürün adı en fazla 200 karakter olabilir.");

            line.RuleFor(l => l.Description)
                .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");

            line.RuleFor(l => l.Quantity)
                .GreaterThan(0).WithMessage("Miktar 0'dan büyük olmalıdır.");

            line.RuleFor(l => l.UnitPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Birim fiyat negatif olamaz.");

            line.RuleFor(l => l.UnitTypeId)
                .NotEmpty().WithMessage("Birim tipi zorunludur.");

            line.RuleFor(l => l.CurrencyId)
                .NotEmpty().WithMessage("Para birimi zorunludur.");
        });
        
    }
}
