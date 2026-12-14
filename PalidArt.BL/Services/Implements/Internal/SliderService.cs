using Microsoft.EntityFrameworkCore;
using PalidArt.BL.DTOs.Slider;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.DAL.Context;

namespace PalidArt.BL.Services.Implements.Internal
{
    public class SliderService : ISliderService
    {
        private readonly PalidArtDbContext _context;
        public SliderService(PalidArtDbContext context)
        {
            _context = context;
        }
        public async Task<List<SliderGetAllDto>> GetAll()
        {
            return await _context.Sliders.
                Where(x=> x.IsDeleted == false)
            .Where(x => x.IsActive).Select(x=> new SliderGetAllDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    SubTitle= x.Subtitle,
                    ImageUrl = x.ImageUrl
                }).ToListAsync();   
        }



        public async Task<SliderGetByIdDto?> GetById(Guid id)
        {
            return await _context.Sliders.Where(x => x.Id == id && !x.IsDeleted)
                .Select(x => new SliderGetByIdDto 
                {
                    Id =x.Id,
                    Title = x.Title,
                    SubTitle = x.Subtitle,
                    ImageUrl= x.ImageUrl,
                    CreatedAt = x.CreatedAt,
                    IsDeleted = x.IsDeleted
                }).FirstOrDefaultAsync();

        }
    }
}
