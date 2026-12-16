using FluentValidation;
using PalidArt.BL.DTOs.Testimonial;

namespace PalidArt.BL.Validators;

public class TestimonialCreateDtoValidator : AbstractValidator<TestimonialCreateDto>
{
    public TestimonialCreateDtoValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().WithMessage("Adınızı daxil edin.").MaximumLength(100);
        RuleFor(x => x.City).NotEmpty().WithMessage("Şəhəri daxil edin.").MaximumLength(50);
        RuleFor(x => x.Comment).NotEmpty().WithMessage("Rəyinizi yazın.").MaximumLength(500);
        RuleFor(x => x.Rating).InclusiveBetween(1, 5).WithMessage("Qiymət 1 ilə 5 arasında olmalıdır.");
    }
}
