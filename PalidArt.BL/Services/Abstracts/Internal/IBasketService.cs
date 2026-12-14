using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.DTOs.Basket;

namespace PalidArt.BL.Services.Abstracts.Internal;

public interface IBasketService
{
    #region Read

    Task<Response<BasketGetDTO>> GetBasketAsync(
        string? userId,
        string? guestId,
        CancellationToken cancellationToken = default);

    #endregion

    #region Create & Update Item

    Task<Response<BasketGetDTO>> AddItemToBasketAsync(
        string? userId,
        string? guestId,
        BasketItemPostDTO dto,
        CancellationToken cancellationToken = default);

    Task<Response<BasketGetDTO>> UpdateItemQuantityAsync(
        Guid basketItemId,
        BasketItemPutDTO dto,
        string? userId,
        string? guestId,
        CancellationToken cancellationToken = default);

    #endregion

    #region Delete

    Task<Response> RemoveItemFromBasketAsync(
        Guid basketItemId,
        string? userId,
        string? guestId,
        CancellationToken cancellationToken = default);

    Task<Response> ClearBasketAsync(
        string? userId,
        string? guestId,
        CancellationToken cancellationToken = default);

    #endregion
    Task<Response> MergeBasketsAsync(string userId, string guestId, CancellationToken cancellationToken = default);
}