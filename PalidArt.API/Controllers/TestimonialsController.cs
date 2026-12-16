using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PalidArt.BL.DTOs.Testimonial;
using PalidArt.BL.Services.Abstracts.Internal;

namespace PalidArt.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestimonialsController : ControllerBase        
{
    private readonly ITestimonialService _testimonialService;

    public TestimonialsController(ITestimonialService testimonialService)
    {
        _testimonialService = testimonialService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var testimonials = await _testimonialService.GetAllTestimonialsAsync();
        return Ok(testimonials);
    }

    [HttpPost]
    [EnableRateLimiting("forms")]
    public async Task<IActionResult> Create([FromBody] TestimonialCreateDto dto)
    {
        await _testimonialService.CreateAsync(dto);
        return StatusCode(StatusCodes.Status201Created);
    }
}