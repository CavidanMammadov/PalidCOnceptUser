using FluentValidation;
using PalidArt.BL.DTOs.Order;

namespace PalidArt.Core.Validators;

public class CheckoutRequestValidator : AbstractValidator<CheckoutRequest>
{
    public CheckoutRequestValidator()
    {
        // Ad email mövzusuna düşür: sətir keçidi olmamalıdır
        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("Adınızı daxil edin.")
            .MaximumLength(150)
            .Must(n => n is null || n.IndexOfAny(['\r', '\n']) < 0).WithMessage("Ad bir sətirdə yazılmalıdır.");

        // DB-də telefon sütunu max 20 simvoldur
        RuleFor(x => x.CustomerPhone)
            .NotEmpty().WithMessage("Telefon nömrəniz tələb olunur.")
            .MaximumLength(20).WithMessage("Telefon nömrəsi çox uzundur.")
            .Matches(@"^\+?[0-9\s\-\(\)]{7,20}$").WithMessage("Telefon nömrəsi düzgün formatda deyil.");

        RuleFor(x => x.CustomerNotes)
            .MaximumLength(1024);
    }
}
