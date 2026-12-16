using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PalidArt.BL.DTOs.Contact;
using PalidArt.BL.Services.Abstracts.Internal;

namespace PalidArt.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ContactController : ControllerBase
{
    private readonly IContactService _contactService;

    public ContactController(IContactService contactService)
    {
        _contactService = contactService;
    }

    [HttpPost]
    [EnableRateLimiting("forms")]
    public async Task<IActionResult> Create([FromBody] CreateContactDTO dto)
    {
        var result = await _contactService.CreateContactAsync(dto);

        if (!result)
            return BadRequest("Mesaj göndərilə bilmədi.");

        return Ok(new { message = "Mesajınız uğurla göndərildi." });
    }
}