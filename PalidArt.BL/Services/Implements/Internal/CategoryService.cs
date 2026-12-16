using Microsoft.EntityFrameworkCore;
using PalidArt.BL.DTOs.Category;
using PalidArt.BL.DTOs.Product;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.DAL.Context;

namespace PalidArt.BL.Services.Implements.Internal;

public class CategoryService : ICategoryService
{
    private readonly PalidArtDbContext _context;

    public CategoryService(PalidArtDbContext context)
    {
        _context = context;
    }

    private static string CleanLang(string? langCode)
        => string.IsNullOrWhiteSpace(langCode) ? "az" : langCode.Split('-')[0].ToLower().Trim();

    public async Task<List<CategoryGetAllDto>> GetAll(string langCode = "az")
    {
        var cleanLang = CleanLang(langCode);

        return await _context.Categories
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .Where(x=> x.IsActive)
            .Select(x => new CategoryGetAllDto
            {
                Id = x.Id,
                Name = x.Translations.Where(t => t.LanguageCode.ToLower().StartsWith(cleanLang)).Select(t => t.Name).FirstOrDefault()
                       ?? x.Translations.Select(t => t.Name).FirstOrDefault()
                       ?? x.Name
                       ?? string.Empty,
                ImageUrl = x.ImageUrl
            })
            .ToListAsync();
    }

    public async Task<CategoryGetByIdDto?> GetById(Guid id, string langCode = "az")
    {
        var cleanLang = CleanLang(langCode);

        return await _context.Categories
            .AsNoTracking()
            .Where(x => x.Id == id && !x.IsDeleted)
            .Select(c => new CategoryGetByIdDto
            {
                Id = c.Id,
                Name = c.Translations.Where(t => t.LanguageCode.ToLower().StartsWith(cleanLang)).Select(t => t.Name).FirstOrDefault()
                       ?? c.Translations.Select(t => t.Name).FirstOrDefault()
                       ?? c.Name
                       ?? string.Empty,
                ImageUrl = c.ImageUrl,
                CreatedAt = c.CreatedAt,
                Products = c.Products
                    .Where(p => !p.IsDeleted && p.IsActive)
                    .Select(p => new ProductCategoryDto
                    {
                        Id = p.Id,
                        Name = p.Translations.Where(t => t.LanguageCode.ToLower().StartsWith(cleanLang)).Select(t => t.Name).FirstOrDefault()
                               ?? p.Translations.Select(t => t.Name).FirstOrDefault()
                               ?? p.Name
                               ?? string.Empty,
                        Price = p.Price,
                        DiscountedPrice = p.DiscountedPrice,
                        DisplayPrice = p.DiscountedPrice ?? p.Price,
                        ImageUrl = p.ImageUrl
                    }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<CategoryGetAllDto>> GetFilteredCategories(string langCode = "az")
    {
        var cleanLang = CleanLang(langCode);

        return await _context.Categories
            .AsNoTracking()
            // Ana səhifə üçün: içində satışda olan məhsul olan kateqoriyalar
            .Where(x => !x.IsDeleted && x.IsActive && x.Products.Any(p => !p.IsDeleted && p.IsActive))
            .Select(x => new CategoryGetAllDto
            {
                Id = x.Id,
                Name = x.Translations.Where(t => t.LanguageCode.ToLower().StartsWith(cleanLang)).Select(t => t.Name).FirstOrDefault()
                       ?? x.Translations.Select(t => t.Name).FirstOrDefault()
                       ?? x.Name
                       ?? string.Empty,
                ImageUrl = x.ImageUrl
            })
            .ToListAsync();
    }
}
