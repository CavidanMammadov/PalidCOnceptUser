using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PalidArt.BL.Services.Abstracts.Internal;

namespace PalidArt.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ContactInfosController : ControllerBase
{
    private readonly IContactInfoService _contactInfoService;

    public ContactInfosController(IContactInfoService contactInfoService)
    {
        _contactInfoService = contactInfoService;
    }

    [HttpGet("contact-info")]
    public async Task<IActionResult> GetContactInfo()
    {
        var response = await _contactInfoService.GetContactInfoAsync();
        return Ok(response);
    }
}
