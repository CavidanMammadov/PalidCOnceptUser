using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PalidArt.BL.Common.Helpers;
using PalidArt.BL.DTOs.Room;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.DAL.Context;

namespace PalidArt.BL.Services.Implements.Internal;

public class RoomService(PalidArtDbContext context, IHttpContextAccessor http) : IRoomService
{
    public Task<List<RoomGetAllDto>> GetAllAsync() => context.Rooms.AsNoTracking()
        .Where(x => x.IsActive)
        .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name)
        .Select(x => new RoomGetAllDto
        {
            Id = x.Id, Name = x.Name, Description = x.Description, ImageUrl = x.ImageUrl, DisplayOrder = x.DisplayOrder
        })
        .ToListAsync();

    public Task<RoomGetByIdDto?> GetByIdAsync(Guid id)
    {
        var lang = RequestLanguage.Get(http);
        return context.Rooms.AsNoTracking()
        .Where(x => x.Id == id && x.IsActive)
        .Select(x => new RoomGetByIdDto
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            ImageUrl = x.ImageUrl,
            DisplayOrder = x.DisplayOrder,
            Images = x.Images.OrderBy(i => i.DisplayOrder).Select(i => new RoomImageGetDto
            {
                Id = i.Id, ImageUrl = i.ImageUrl, DisplayOrder = i.DisplayOrder, IsPrimary = i.IsPrimary
            }).ToList(),
            Hotspots = x.Hotspots.Where(h => h.Product.IsActive).OrderBy(h => h.Label).Select(h => new RoomHotspotGetDto
            {
                Id = h.Id,
                ProductId = h.ProductId,
                ProductName = h.Product.Translations.Where(t => t.LanguageCode.ToLower().StartsWith(lang)).Select(t => t.Name).FirstOrDefault() ?? h.Product.Name,
                ProductPrice = h.Product.Price,
                ProductDiscountedPrice = h.Product.DiscountedPrice,
                ProductDisplayPrice = h.Product.DiscountedPrice ?? h.Product.Price,
                ProductImageUrl = h.Product.ImageUrl,
                Label = h.Label,
                X = h.X,
                Y = h.Y,
                Description = h.Description
            }).ToList()
        })
        .FirstOrDefaultAsync();
    }
}
