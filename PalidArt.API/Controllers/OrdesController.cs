using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PalidArt.API.Extensions;
using PalidArt.BL.DTOs.Order;
using PalidArt.BL.Services.Abstracts.Internal;
using System.Security.Claims;

namespace PalidArt.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous] // Qeydiyyatsız müştəri də sifariş verə bilər (səbət cookie ilə tanınır)
public class OrdersController(IOrderService service) : ControllerBase
{
    /// <summary>Səbəti rəsmiləşdirir: sifariş yaranır, email və admin bildirişi gedir.</summary>
    [HttpPost("checkout")]
    [EnableRateLimiting("checkout")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
        => Ok(await service.CheckoutAsync(UserId, Request.GetGuestId(), request));

    /// <summary>Səbətdəki məhsulların qaiməsi ilə hazır WhatsApp linki.</summary>
    [HttpGet("whatsapp")]
    public async Task<IActionResult> WhatsApp(CancellationToken ct)
        => Ok(await service.GetWhatsAppOrderAsync(UserId, Request.GetGuestId(), ct));

    private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
}
