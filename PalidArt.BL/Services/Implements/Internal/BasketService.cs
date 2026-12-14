using Microsoft.EntityFrameworkCore;
using PalidArt.BL.Common;
using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.DTOs.Basket;
using PalidArt.BL.Exceptions.Common;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.Core.Entities;
using PalidArt.DAL.Context;

namespace PalidArt.BL.Services.Implements;

public class BasketService : IBasketService
{
    private const int MaxQuantityPerItem = 100;

    private readonly PalidArtDbContext _context;
    private readonly DbSet<Basket> _baskets;
    private readonly DbSet<BasketItem> _basketItems;
    private readonly DbSet<Product> _products;

    public BasketService(PalidArtDbContext context)
    {
        _context = context;
        _baskets = _context.Set<Basket>();
        _basketItems = _context.Set<BasketItem>();
        _products = _context.Set<Product>();
    }

    #region Read

    public async Task<Response<BasketGetDTO>> GetBasketAsync(
        string? userId,
        string? guestId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserOrGuest(userId, guestId);

        var basket = await GetBasketQuery(userId, guestId)
            .AsNoTracking()
            .Select(b => new BasketGetDTO
            {
                Id = b.Id,
                Items = b.Items.Where(i => !i.IsDeleted).Select(i => new BasketItemGetDTO
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    ProductImageUrl = i.Product.ImageUrl,
                    SelectedSize = i.SelectedSize,
                    AdditionalNotes = i.AdditionalNotes,
                    HasBalloons = i.HasBalloons,
                    Gift = i.Gift,
                    // Seçilmiş ölçünün qiyməti; ölçüsüz məhsulda Product.Price
                    UnitPrice = i.Product.Sizes
                        .Where(s => !s.IsDeleted && s.Size == i.SelectedSize)
                        .Select(s => (decimal?)s.Price)
                        .FirstOrDefault() ?? i.Product.Price,
                    Quantity = i.Quantity
                }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        basket ??= new BasketGetDTO
        {
            Id = Guid.Empty,
            Items = new List<BasketItemGetDTO>()
        };

        foreach (var item in basket.Items)
        {
            // Balon / hədiyyə əlavələri vahid qiymətə əlavə olunur
            item.ExtrasPrice = ProductPricing.ResolveExtrasPrice(item.HasBalloons, item.Gift);
            item.UnitPrice += item.ExtrasPrice;
            item.TotalPrice = item.UnitPrice * item.Quantity;
        }

        basket.GrandTotal = basket.Items.Sum(i => i.TotalPrice);

        return Response<BasketGetDTO>.GetSuccessResponse(basket, "Səbət uğurla əldə edildi.");
    }

    #endregion

    #region Create & Update Item

    public async Task<Response<BasketGetDTO>> AddItemToBasketAsync(
        string? userId,
        string? guestId,
        BasketItemPostDTO dto,
        CancellationToken cancellationToken = default)
    {
        ValidateUserOrGuest(userId, guestId);
        ValidateQuantity(dto.Quantity);

        var product = await _products
            .Include(p => p.Sizes)
            .FirstOrDefaultAsync(p => p.Id == dto.ProductId && !p.IsDeleted, cancellationToken);

        if (product is null)
            throw new NotFoundException("Məhsul tapılmadı.");

        // Ölçünün bu məhsul üçün mövcud olub-olmadığını yoxlayır (səhv olsa exception atır)
        ProductPricing.ResolveUnitPrice(product, dto.SelectedSize);

        if (!Enum.IsDefined(dto.Gift))
            throw new InvalidOperationException("Hədiyyə seçimi düzgün deyil.");

        var actor = userId ?? guestId ?? "Guest";
        var now = DateTime.UtcNow;

        // Soft-deleted səbəti də bərpa edə bilmək üçün IgnoreQueryFilters
        var basket = await _baskets
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(b => (!string.IsNullOrEmpty(userId) && b.UserId == userId) ||
                                      (string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(guestId) && b.GuestId == guestId),
                cancellationToken);

        var isNewBasket = basket is null;

        if (basket is null)
        {
            basket = new Basket
            {
                Id = Guid.NewGuid(),
                UserId = string.IsNullOrEmpty(userId) ? null : userId,
                GuestId = string.IsNullOrEmpty(userId) ? guestId : null,
                CreatedBy = actor,
                Items = new List<BasketItem>()
            };
            await _baskets.AddAsync(basket, cancellationToken);
        }
        else if (basket.IsDeleted)
        {
            basket.IsDeleted = false;
            basket.DeletedAt = null;
            basket.DeletedBy = null;
        }

        BasketItem? existingItem = null;
        if (!isNewBasket)
        {
            existingItem = await _basketItems
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(i => i.BasketId == basket.Id &&
                                          i.ProductId == dto.ProductId &&
                                          i.SelectedSize == dto.SelectedSize &&
                                          i.HasBalloons == dto.HasBalloons &&
                                          i.Gift == dto.Gift,
                    cancellationToken);
        }

        if (existingItem is not null)
        {
            if (existingItem.IsDeleted)
            {
                existingItem.IsDeleted = false;
                existingItem.DeletedAt = null;
                existingItem.DeletedBy = null;
                existingItem.Quantity = dto.Quantity;
            }
            else
            {
                var newQuantity = existingItem.Quantity + dto.Quantity;
                if (newQuantity > MaxQuantityPerItem)
                    throw new InvalidOperationException($"Bir məhsuldan maksimum {MaxQuantityPerItem} ədəd əlavə etmək olar.");

                existingItem.Quantity = newQuantity;
            }

            existingItem.AdditionalNotes = dto.AdditionalNotes ?? existingItem.AdditionalNotes;
            existingItem.LastModifiedBy = actor;
            existingItem.LastModifiedAt = now;
        }
        else
        {
            var newItem = new BasketItem
            {
                Id = Guid.NewGuid(),
                BasketId = basket.Id,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                SelectedSize = dto.SelectedSize,
                AdditionalNotes = dto.AdditionalNotes,
                HasBalloons = dto.HasBalloons,
                Gift = dto.Gift,
                CreatedBy = actor
            };

            await _basketItems.AddAsync(newItem, cancellationToken);
        }

        basket.LastModifiedBy = actor;
        basket.LastModifiedAt = now;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetBasketAsync(userId, guestId, cancellationToken);
    }

    public async Task<Response<BasketGetDTO>> UpdateItemQuantityAsync(
        Guid basketItemId,
        BasketItemPutDTO dto,
        string? userId,
        string? guestId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserOrGuest(userId, guestId);

        if (dto.Quantity > MaxQuantityPerItem)
            throw new InvalidOperationException($"Bir məhsuldan maksimum {MaxQuantityPerItem} ədəd əlavə etmək olar.");

        var item = await FindOwnedItemAsync(basketItemId, userId, guestId, cancellationToken);

        var actor = userId ?? guestId ?? "Guest";
        var now = DateTime.UtcNow;

        if (dto.Quantity <= 0)
        {
            item.IsDeleted = true;
            item.DeletedBy = actor;
            item.DeletedAt = now;
        }
        else
        {
            item.Quantity = dto.Quantity;
            item.LastModifiedBy = actor;
            item.LastModifiedAt = now;
        }

        item.Basket.LastModifiedBy = actor;
        item.Basket.LastModifiedAt = now;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetBasketAsync(userId, guestId, cancellationToken);
    }

    #endregion

    #region Delete

    public async Task<Response> RemoveItemFromBasketAsync(
        Guid basketItemId,
        string? userId,
        string? guestId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserOrGuest(userId, guestId);

        var item = await FindOwnedItemAsync(basketItemId, userId, guestId, cancellationToken);

        var actor = userId ?? guestId ?? "Guest";
        var now = DateTime.UtcNow;

        item.IsDeleted = true;
        item.DeletedBy = actor;
        item.DeletedAt = now;

        item.Basket.LastModifiedBy = actor;
        item.Basket.LastModifiedAt = now;

        await _context.SaveChangesAsync(cancellationToken);

        return Response.GetSuccessResponse("Məhsul səbətdən uğurla silindi.");
    }

    public async Task<Response> ClearBasketAsync(
        string? userId,
        string? guestId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserOrGuest(userId, guestId);

        var basket = await GetBasketQuery(userId, guestId)
            .Include(b => b.Items)
            .FirstOrDefaultAsync(cancellationToken);

        if (basket is null)
            throw new NotFoundException("Səbət tapılmadı.");

        var actor = userId ?? guestId ?? "Guest";
        var now = DateTime.UtcNow;

        foreach (var item in basket.Items.Where(i => !i.IsDeleted))
        {
            item.IsDeleted = true;
            item.DeletedBy = actor;
            item.DeletedAt = now;
        }

        basket.LastModifiedBy = actor;
        basket.LastModifiedAt = now;

        await _context.SaveChangesAsync(cancellationToken);

        return Response.GetSuccessResponse("Səbət uğurla təmizləndi.");
    }

    #endregion

    #region Merge

    public async Task<Response> MergeBasketsAsync(string userId, string guestId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(guestId))
            return Response.GetSuccessResponse("İnteqrasiya üçün ID-lər kifayət deyil.");

        var guestBasket = await _baskets
            .Include(b => b.Items)
            .FirstOrDefaultAsync(b => !b.IsDeleted && b.GuestId == guestId, cancellationToken);

        if (guestBasket is null || !guestBasket.Items.Any(i => !i.IsDeleted))
            return Response.GetSuccessResponse("Qonaq səbətində məhsul yoxdur.");

        var userBasket = await _baskets
            .Include(b => b.Items)
            .FirstOrDefaultAsync(b => !b.IsDeleted && b.UserId == userId, cancellationToken);

        var now = DateTime.UtcNow;

        if (userBasket is null)
        {
            guestBasket.UserId = userId;
            guestBasket.GuestId = null;
            guestBasket.LastModifiedBy = userId;
            guestBasket.LastModifiedAt = now;
        }
        else
        {
            var activeGuestItems = guestBasket.Items.Where(i => !i.IsDeleted).ToList();

            foreach (var guestItem in activeGuestItems)
            {
                var userItem = userBasket.Items.FirstOrDefault(i =>
                    !i.IsDeleted &&
                    i.ProductId == guestItem.ProductId &&
                    i.SelectedSize == guestItem.SelectedSize &&
                    i.HasBalloons == guestItem.HasBalloons &&
                    i.Gift == guestItem.Gift);

                if (userItem is not null)
                {
                    userItem.Quantity = Math.Min(userItem.Quantity + guestItem.Quantity, MaxQuantityPerItem);
                    userItem.LastModifiedBy = userId;
                    userItem.LastModifiedAt = now;

                    guestItem.IsDeleted = true;
                    guestItem.DeletedBy = userId;
                    guestItem.DeletedAt = now;
                }
                else
                {
                    guestItem.BasketId = userBasket.Id;
                    guestItem.LastModifiedBy = userId;
                    guestItem.LastModifiedAt = now;
                }
            }

            guestBasket.IsDeleted = true;
            guestBasket.DeletedBy = userId;
            guestBasket.DeletedAt = now;

            userBasket.LastModifiedBy = userId;
            userBasket.LastModifiedAt = now;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Response.GetSuccessResponse("Səbətlər uğurla birləşdirildi.");
    }

    #endregion

    #region Private Helpers

    private IQueryable<Basket> GetBasketQuery(string? userId, string? guestId)
    {
        if (!string.IsNullOrEmpty(userId))
            return _baskets.Where(b => !b.IsDeleted && b.UserId == userId);

        return _baskets.Where(b => !b.IsDeleted && b.GuestId == guestId);
    }

    private async Task<BasketItem> FindOwnedItemAsync(
        Guid basketItemId, string? userId, string? guestId, CancellationToken cancellationToken)
    {
        var item = await _basketItems
            .Include(i => i.Basket)
            .FirstOrDefaultAsync(i => i.Id == basketItemId && !i.IsDeleted && !i.Basket.IsDeleted &&
                                      ((!string.IsNullOrEmpty(userId) && i.Basket.UserId == userId) ||
                                       (string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(guestId) && i.Basket.GuestId == guestId)),
                cancellationToken);

        return item ?? throw new NotFoundException("Səbət elementi tapılmadı və ya sizə aid deyil.");
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0 || quantity > MaxQuantityPerItem)
            throw new InvalidOperationException($"Miqdar 1 ilə {MaxQuantityPerItem} arasında olmalıdır.");
    }

    private static void ValidateUserOrGuest(string? userId, string? guestId)
    {
        if (string.IsNullOrWhiteSpace(userId) && string.IsNullOrWhiteSpace(guestId))
            throw new NotFoundException("İstifadəçi identifikasiya oluna bilmədi. UserId və ya GuestId təqdim edilməlidir.");
    }

    #endregion
}

