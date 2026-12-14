using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PalidArt.BL.Services.Abstracts.Internal;

namespace PalidArt.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController(ICategoryService _service) : ControllerBase
{
    // Header-dən "Accept-Language" (məs: "az", "en") oxuyur, yoxdursa "az" qaytarır
    private string CurrentLangCode =>
        Request.Headers["Accept-Language"].ToString().Split(',').FirstOrDefault()?.Trim() is { Length: > 0 } lang
            ? lang
            : "az";

    // GET: api/Categories?lang=az
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? lang)
    {
        var selectedLang = !string.IsNullOrWhiteSpace(lang) ? lang : CurrentLangCode;
        var datas = await _service.GetAll(selectedLang);
        return Ok(datas);
    }

    // GET: api/Categories/guid-id?lang=az
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> Get(Guid id, [FromQuery] string? lang)
    {
        var selectedLang = !string.IsNullOrWhiteSpace(lang) ? lang : CurrentLangCode;
        var data = await _service.GetById(id, selectedLang);

        if (data == null)
            return NotFound(new { message = "Kateqoriya tapılmadı." });

        return Ok(data);
    }

    // GET: api/Categories/filtered?lang=az
    [HttpGet("filtered")]
    public async Task<IActionResult> GetFilteredCategories([FromQuery] string? lang)
    {
        var selectedLang = !string.IsNullOrWhiteSpace(lang) ? lang : CurrentLangCode;
        var categories = await _service.GetFilteredCategories(selectedLang);
        return Ok(categories);
    }
}
