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
                    .Where(p => !p.IsDeleted)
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

        var includedIds = new HashSet<Guid>
        {
            Guid.Parse("369b61c1-d93a-44eb-f403-08df1b3822af"),
            Guid.Parse("b1774094-1c77-4f73-f404-08df1b3822af"),
            Guid.Parse("3166faaf-116b-4967-f405-08df1b3822af"),
            Guid.Parse("566de5da-4bc6-4242-25cb-08df1bbc33af"),
            Guid.Parse("abcfe0e2-a3af-4c8d-25cc-08df1bbc33af"),
            Guid.Parse("67260c8d-65e3-4c7b-25cd-08df1bbc33af")
        };

        return await _context.Categories
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsActive && includedIds.Contains(x.Id))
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
