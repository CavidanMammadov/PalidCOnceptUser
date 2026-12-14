using Microsoft.EntityFrameworkCore;
using PalidArt.BL.DTOs.Testimonial;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.Core.Entities;
using PalidArt.DAL.Context;

namespace PalidArt.BL.Services.Implements.Internal;

public class TestimonialService : ITestimonialService
{
    private readonly PalidArtDbContext _context;

    public TestimonialService(PalidArtDbContext context)
    {
        _context = context;
    }

    public async Task<List<TestimonialGetAllDto>> GetAllTestimonialsAsync()
    {
        var testimonialsData = await _context.Set<Testimonial>()
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Select(t => new
            {
                t.Id,
                t.FullName,
                t.City,
                t.Comment,
                t.Rating
            })
            .ToListAsync();

        return testimonialsData.Select(t => new TestimonialGetAllDto
        {
            Id = t.Id,
            FullName = t.FullName,
            City = t.City,
            Comment = t.Comment,
            Rating = t.Rating,
            Initials = string.IsNullOrWhiteSpace(t.FullName)
                ? string.Empty
                : string.Join("", t.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                            .Select(x => x[0])).ToUpper()
        }).ToList();
    }

    public async Task CreateAsync(TestimonialCreateDto dto)
    {
        var testimonial = new Testimonial
        {
            FullName = dto.FullName,
            City = dto.City,
            Comment = dto.Comment,
            Rating = Math.Clamp(dto.Rating, 1, 5)
        };

        await _context.Set<Testimonial>().AddAsync(testimonial);
        await _context.SaveChangesAsync();
    }
}