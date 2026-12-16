using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PalidArt.BL.Services.Abstracts.Internal;

namespace PalidArt.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class WishlistsController(IWishlistService _service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var response = await _service.GetWishlistAsync(cancellationToken);
        return Ok(response);
    }

    [HttpPost("{productId:guid}")]
    public async Task<IActionResult> Toggle(Guid productId)
    {
        var response = await _service.ToggleProductInWishlistAsync(productId);
        return Ok(response);
    }
}