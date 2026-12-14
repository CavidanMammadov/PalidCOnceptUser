using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PalidArt.BL.Services.Abstracts.Internal;

namespace PalidArt.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SlidersController(ISliderService _service) : ControllerBase
{

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var data = await _service.GetById(id);
        return Ok(data);
    }
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool isDeleted = false)
    {
        var datas = await _service.GetAll();
        return Ok(datas);
    }
}