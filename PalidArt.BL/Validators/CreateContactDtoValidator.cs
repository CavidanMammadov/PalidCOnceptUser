using FluentValidation;
using PalidArt.BL.DTOs.Contact;

namespace PalidArt.BL.Validators;

public class CreateContactDtoValidator : AbstractValidator<CreateContactDTO>
{
    public CreateContactDtoValidator()
    {
        // Ad email mövzusuna düşür: sətir keçidi olmamalıdır
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50).Must(NoNewLine).WithMessage("Ad bir sətirdə yazılmalıdır.");
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50).Must(NoNewLine).WithMessage("Soyad bir sətirdə yazılmalıdır.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(100);
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Message).NotEmpty().MaximumLength(1000);
    }

    private static bool NoNewLine(string? value) => value is null || value.IndexOfAny(['\r', '\n']) < 0;
}
