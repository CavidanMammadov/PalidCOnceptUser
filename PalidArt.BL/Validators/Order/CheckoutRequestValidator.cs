using FluentValidation;
using PalidArt.BL.DTOs.Order;
using PalidArt.Core.Entities;
using PalidArt.Core.Enums;

namespace PalidArt.Core.Validators;

public class CheckoutRequestValidator : AbstractValidator<CheckoutRequest>
{
    public CheckoutRequestValidator()
    {
        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("Adınızı daxil edin.")
            .MaximumLength(150);

        // DB-də telefon sütunları max 20 simvoldur
        RuleFor(x => x.CustomerPhone)
            .NotEmpty().WithMessage("Telefon nömrəniz tələb olunur.")
            .MaximumLength(20).WithMessage("Telefon nömrəsi çox uzundur.")
            .Matches(@"^\+?[0-9\s\-\(\)]{7,20}$").WithMessage("Telefon nömrəsi düzgün formatda deyil.");

        RuleFor(x => x.RecipientPhone)
            .MaximumLength(20).WithMessage("Alıcının telefon nömrəsi çox uzundur.")
            .Matches(@"^\+?[0-9\s\-\(\)]{7,20}$").WithMessage("Alıcının telefon nömrəsi düzgün formatda deyil.")
            .When(x => !string.IsNullOrWhiteSpace(x.RecipientPhone));

        RuleFor(x => x.DeliveryMethod)
            .IsInEnum().WithMessage("Çatdırılma üsulu düzgün seçilməyib.");

        RuleFor(x => x.DeliveryAddress)
            .NotEmpty().WithMessage("Çatdırılma ünvanı tələb olunur.")
            .MaximumLength(500)
            .When(x => x.DeliveryMethod != DeliveryMethod.PickupFromStore);

        // Bakı vaxtı (UTC+4) ilə — OrderService-dəki yoxlama ilə eyni
        RuleFor(x => x.DeliveryDate)
            .Must(date => date.Date >= DateTime.UtcNow.AddHours(4).Date)
            .WithMessage("Çatdırılma tarixi keçmiş tarix ola bilməz.");

        RuleFor(x => x.DeliveryInterval)
            .NotEmpty().WithMessage("Çatdırılma saat aralığını seçin.")
            .MaximumLength(50);

        RuleFor(x => x.CardMessage)
            .MaximumLength(1000);

        RuleFor(x => x.CustomerNotes)
            .MaximumLength(1024);

        RuleFor(x => x.AgreedToTerms)
            .Equal(true).WithMessage("Təklif Sazişini qəbul etmək lazımdır.");
    }
}
