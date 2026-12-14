namespace PalidArt.BL.DTOs.Testimonial;

public record TestimonialCreateDto
{
    public string FullName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public int Rating { get; set; } = 5;
}
