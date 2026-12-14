using FluentValidation;
using PalidArt.BL.DTOs.Auth;

namespace PalidArt.BL.Validators.Auth;

public class VerifyOtpDtoValidator : AbstractValidator<VerifyOtpDTO>
{
    public VerifyOtpDtoValidator()
    {
        RuleFor(dto => dto.Identifier)
            .NotEmpty().WithMessage("İdentifikator daxil edilməlidir.")
            .MaximumLength(320); 

        RuleFor(dto => dto.Code)
            .Matches("^\\d{6}$").WithMessage("Kod 6 rəqəmli ədəd olmalıdır.");
    }
}