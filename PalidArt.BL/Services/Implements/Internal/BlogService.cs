using Microsoft.EntityFrameworkCore;
using PalidArt.BL.DTOs.Blog;
using PalidArt.BL.Exceptions.Common;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.DAL.Context;

namespace PalidArt.BL.Services.Implements.Internal;

public class BlogService : IBlogService
{
    private readonly PalidArtDbContext _context;
    public BlogService(PalidArtDbContext context)
    {
        _context = context;
    }
    public Task<List<BlogGetAllDto>> GetAllAsync()
    {
        return _context.Blogs.Where(x => x.IsDeleted == false)
            .Where(x => x.IsActive)
            .Select(x => new BlogGetAllDto
        {
            Id = x.Id,
            Title = x.Title,
            Subtitle = x.Subtitle,
            ImageUrl = x.ImageUrl
        }).ToListAsync();
    }

    public async Task<BlogGetById> GetByIdAsync(Guid id)
    {
        var data = await _context.Blogs.Where(x => x.Id == id && x.IsDeleted == false && x.IsActive).Select(x => new BlogGetById
        {
            Id = x.Id,
            Title = x.Title,
            Subtitle = x.Subtitle,
            Description = x.Description,
            ImageUrl = x.ImageUrl
        }).FirstOrDefaultAsync();
        if (data is null) throw new NotFoundException("Blog tapılmadı.");
        return data;
    }

    public async Task<List<BlogGetAllDto>> GetWithPaginationAsync(int take, int page)
    {
        page = Math.Max(page, 1);
        take = Math.Clamp(take, 1, 100);
        var blogs = await _context.Blogs
            .Where(x => x.IsDeleted == false && x.IsActive)
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * take)
            .Take(take)
            .Select(x => new BlogGetAllDto
            {
                Id = x.Id,
                Title = x.Title,
                Subtitle = x.Subtitle,
                ImageUrl = x.ImageUrl
            })
            .ToListAsync();

        return blogs;
    }
}
