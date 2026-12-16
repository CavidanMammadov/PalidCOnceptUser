using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using PalidArt.API.Extensions;
using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.DTOs.Basket;
using PalidArt.BL.Services.Abstracts.Internal;

namespace PalidArt.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BasketsController : ControllerBase
{
    private readonly IBasketService _basketService;

    public BasketsController(IBasketService basketService)
    {
        _basketService = basketService;
    }

    #region Read

    [HttpGet]
    public async Task<ActionResult<Response<BasketGetDTO>>> GetBasket(CancellationToken cancellationToken)
    {
        var (userId, guestId) = GetUserAndGuestId();
        var response = await _basketService.GetBasketAsync(userId, guestId, cancellationToken);
        return Ok(response);
    }

    #endregion

    #region Create & Update

    [HttpPost("items")]
    public async Task<ActionResult<Response<BasketGetDTO>>> AddItem(
        [FromBody] BasketItemPostDTO dto,
        CancellationToken cancellationToken)
    {
        var (userId, guestId) = GetUserAndGuestId();
        var response = await _basketService.AddItemToBasketAsync(userId, guestId, dto, cancellationToken);
        return Ok(response);
    }

    [HttpPut("items/{basketItemId:guid}")]
    public async Task<ActionResult<Response<BasketGetDTO>>> UpdateItemQuantity(
        [FromRoute] Guid basketItemId,
        [FromBody] BasketItemPutDTO dto,
        CancellationToken cancellationToken)
    {
        var (userId, guestId) = GetUserAndGuestId();
        var response = await _basketService.UpdateItemQuantityAsync(basketItemId, dto, userId, guestId, cancellationToken);
        return Ok(response);
    }

    #endregion

    #region Delete

    [HttpDelete("items/{basketItemId:guid}")]
    public async Task<ActionResult<Response>> RemoveItem(
        [FromRoute] Guid basketItemId,
        CancellationToken cancellationToken)
    {
        var (userId, guestId) = GetUserAndGuestId();
        var response = await _basketService.RemoveItemFromBasketAsync(basketItemId, userId, guestId, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("clear")]
    public async Task<ActionResult<Response>> ClearBasket(CancellationToken cancellationToken)
    {
        var (userId, guestId) = GetUserAndGuestId();
        var response = await _basketService.ClearBasketAsync(userId, guestId, cancellationToken);
        return Ok(response);
    }

    #endregion

    #region Helpers

    private (string? userId, string? guestId) GetUserAndGuestId()
    {
        // 1. Daxil olmuş istifadəçinin ID-sini JWT Claim-dən götürürük
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // 2. Daxil olmayıbsa, cookie-dəki GuestId (yoxdursa yaradılır)
        var guestId = string.IsNullOrEmpty(userId) ? HttpContext.GetOrCreateGuestId() : null;

        return (userId, guestId);
    }

    #endregion
}
