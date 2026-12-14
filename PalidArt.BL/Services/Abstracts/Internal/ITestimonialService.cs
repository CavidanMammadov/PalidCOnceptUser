using PalidArt.BL.DTOs.Testimonial;

namespace PalidArt.BL.Services.Abstracts.Internal;

public interface ITestimonialService
{
    Task<List<TestimonialGetAllDto>> GetAllTestimonialsAsync();
    Task CreateAsync(TestimonialCreateDto dto);
}
