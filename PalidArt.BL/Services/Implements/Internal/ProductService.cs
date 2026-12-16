using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.DTOs.Product;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.Core.Entities;
using PalidArt.DAL.Context;

namespace PalidArt.BL.Services.Implements.Internal;

public class ProductService(PalidArtDbContext context, ICurrentUserService currentUser) : IProductService
{
    private const int MaxPageSize = 100;

    private static string CleanLang(string? langCode)
        => string.IsNullOrWhiteSpace(langCode) ? "az" : langCode.Split('-')[0].ToLower().Trim();

    public async Task<List<ProductGetAllDto>> GetAllProductsAsync(string langCode = "az")
    {
        var cleanLang = CleanLang(langCode);
        return await context.Products.AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsActive)
            .Select(ListItem(cleanLang))
            .ToListAsync();
    }

    public async Task<Response<List<ProductGetAllDto>>> GetAllCatagoryProductsAsync(ProductFilterDTO filter, string langCode = "az", CancellationToken cancellationToken = default)
    {
        var cleanLang = CleanLang(langCode);
        IQueryable<Product> query = context.Products.AsNoTracking().Where(x => !x.IsDeleted && x.IsActive);

        if (filter.CategoryId.HasValue && filter.CategoryId.Value != Guid.Empty)
            query = query.Where(x => x.CategoryId == filter.CategoryId.Value);
        if (filter.MinPrice.HasValue)
            query = query.Where(p => (p.DiscountedPrice ?? p.Price) >= filter.MinPrice.Value);
        if (filter.MaxPrice.HasValue)
            query = query.Where(p => (p.DiscountedPrice ?? p.Price) <= filter.MaxPrice.Value);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(p => (p.Name != null && p.Name.ToLower().Contains(search)) || p.Translations.Any(t => t.Name.ToLower().Contains(search)));
        }

        var sortBy = filter.SortBy;
        if (sortBy == ProductSortType.Default)
            query = query.OrderByDescending(x => x.CreatedAt);

        var projected = query.Select(ListItem(cleanLang));
        projected = sortBy switch
        {
            ProductSortType.NameAsc => projected.OrderBy(x => x.Name),
            ProductSortType.NameDesc => projected.OrderByDescending(x => x.Name),
            _ => projected
        };

        var products = await projected.ToListAsync(cancellationToken);
        return Response<List<ProductGetAllDto>>.GetSuccessResponse(products, "Məhsullar uğurla gətirildi.");
    }

    public async Task<ProductGetDTO?> GetProductByIdAsync(Guid id, string langCode = "az")
    {
        var cleanLang = CleanLang(langCode);
        Guid.TryParse(currentUser.UserId, out var userId);
        return await context.Products.AsNoTracking()
            .Where(x => x.Id == id && !x.IsDeleted && x.IsActive)
            .Select(x => new ProductGetDTO
            {
                Id = x.Id,
                Name = x.Translations.Where(t => t.LanguageCode.ToLower().StartsWith(cleanLang)).Select(t => t.Name).FirstOrDefault() ?? x.Translations.Select(t => t.Name).FirstOrDefault() ?? x.Name,
                Description = x.Translations.Where(t => t.LanguageCode.ToLower().StartsWith(cleanLang)).Select(t => t.Description).FirstOrDefault() ?? x.Translations.Select(t => t.Description).FirstOrDefault() ?? x.Description,
                Price = x.Price,
                DiscountedPrice = x.DiscountedPrice,
                DisplayPrice = x.DiscountedPrice ?? x.Price,
                ImageUrl = x.ImageUrl,
                Images = x.Images.Where(i => !i.IsDeleted).Select(i => new ProductImageDTO { ImageUrl = i.ImageUrl }).ToList(),
                CategoryId = x.CategoryId,
                CategoryName = x.Category.Name,
                IsInWishlist = x.Wishlists.Any(w => w.UserId == userId)
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<ProductGetAllDto>> GetWithPagination(int take, int page, string langCode = "az")
    {
        var cleanLang = CleanLang(langCode);
        page = Math.Max(page, 1);
        take = Math.Clamp(take, 1, MaxPageSize);
        return await context.Products.AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsActive)
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * take)
            .Take(take)
            .Select(ListItem(cleanLang))
            .ToListAsync();
    }

    private static Expression<Func<Product, ProductGetAllDto>> ListItem(string cleanLang) => product => new ProductGetAllDto
    {
        Id = product.Id,
        CatagoryId = product.CategoryId,
        CatagoryName = product.Category != null ? product.Category.Name : string.Empty,
        Name = product.Translations.Where(t => t.LanguageCode.ToLower().StartsWith(cleanLang)).Select(t => t.Name).FirstOrDefault() ?? product.Translations.Select(t => t.Name).FirstOrDefault() ?? product.Name,
        Price = product.Price,
        DiscountedPrice = product.DiscountedPrice,
        DisplayPrice = product.DiscountedPrice ?? product.Price,
        ImageUrl = product.ImageUrl
    };
}
