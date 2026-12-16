using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PalidArt.BL.Common.Helpers;
using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.DTOs;
using PalidArt.BL.DTOs.Product;
using PalidArt.BL.Exceptions;
using PalidArt.BL.Exceptions.Common;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.Core.Entities;
using PalidArt.DAL.Context;

namespace PalidArt.BL.Services.Implements.Internal;

public class WishlistService : IWishlistService
{
    private readonly PalidArtDbContext _context;
    private readonly IHttpContextAccessor _http;
    private readonly DbSet<Wishlist> _wishlists;
    private readonly DbSet<Product> _products;
    private readonly ICurrentUserService _currentUserService;

    public WishlistService(PalidArtDbContext context, ICurrentUserService currentUserService, IHttpContextAccessor http)
    {
        _http = http;
        _context = context;
        _wishlists = _context.Set<Wishlist>();
        _products = _context.Set<Product>();
        _currentUserService = currentUserService;
    }

    public async Task<Response<WishlistGetDTO>> GetWishlistAsync(CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var lang = RequestLanguage.Get(_http);

        var wishlist = await _wishlists.AsNoTracking()
            .Where(w => w.UserId == userId)
            .Select(w => new WishlistGetDTO
            {
                Id = w.Id,
                Products = w.Products
                    .Where(p => !p.IsDeleted)
                    .Select(p => new ProductGetDTO
                    {
                        Id = p.Id,
                        Name = p.Translations.Where(t => t.LanguageCode.ToLower().StartsWith(lang)).Select(t => t.Name).FirstOrDefault() ?? p.Name,
                        Description = p.Translations.Where(t => t.LanguageCode.ToLower().StartsWith(lang)).Select(t => t.Description).FirstOrDefault() ?? p.Description,
                        Price = p.Price,
                        DiscountedPrice = p.DiscountedPrice,
                        DisplayPrice = p.DiscountedPrice ?? p.Price,
                        ImageUrl = p.ImageUrl,
                        CategoryId = p.CategoryId,
                        CategoryName = p.Category.Name,
                        IsInWishlist = true
                    }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (wishlist is null)
        {
            return Response<WishlistGetDTO>.GetSuccessResponse(
                new WishlistGetDTO(), "Seçilmişlər siyahısı boşdur.");
        }

        foreach (var product in wishlist.Products)
        {
            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                var idx = product.ImageUrl.IndexOf("wwwroot", StringComparison.OrdinalIgnoreCase);
                if (idx >= 0)
                    product.ImageUrl = product.ImageUrl[(idx + 7)..].Replace('\\', '/');
            }
        }

        return Response<WishlistGetDTO>.GetSuccessResponse(wishlist, "Seçilmişlər siyahısı uğurla əldə edildi.");
    }

    public async Task<Response<NoContent>> ToggleProductInWishlistAsync(Guid productId)
    {
        var userId = GetCurrentUserId();

        var product = await _products.FirstOrDefaultAsync(p => p.Id == productId && !p.IsDeleted);
        if (product is null)
            throw new NotFoundException("Məhsul tapılmadı.");

        var wishlist = await _wishlists
            .Include(w => w.Products)
            .FirstOrDefaultAsync(w => w.UserId == userId);

        if (wishlist is null)
        {
            wishlist = new Wishlist
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Products = [product]
            };
            await _wishlists.AddAsync(wishlist);
            await _context.SaveChangesAsync();
            return Response<NoContent>.GetSuccessResponse(null, "Məhsul seçilmişlər siyahısına əlavə edildi.");
        }

        var existingProduct = wishlist.Products.FirstOrDefault(p => p.Id == productId);
        if (existingProduct is not null)
        {
            wishlist.Products.Remove(existingProduct);
            await _context.SaveChangesAsync();
            return Response<NoContent>.GetSuccessResponse(null, "Məhsul seçilmişlər siyahısından silindi.");
        }

        wishlist.Products.Add(product);
        await _context.SaveChangesAsync();

        return Response<NoContent>.GetSuccessResponse(null, "Məhsul seçilmişlər siyahısına əlavə edildi.");
    }

    private Guid GetCurrentUserId()
    {
        if (string.IsNullOrWhiteSpace(_currentUserService.UserId) ||
            !Guid.TryParse(_currentUserService.UserId, out var userId))
        {
            throw new UnauthorizedAccessException("İstifadəçi təyin olunmayıb və ya token etibarsızdır.");
        }

        return userId;
    }
}
