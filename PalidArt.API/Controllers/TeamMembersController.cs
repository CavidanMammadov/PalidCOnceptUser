using Microsoft.AspNetCore.Mvc;
using PalidArt.BL.Services.Abstracts.Internal;

namespace PalidArt.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TeamMembersController(ITeamMemberService _service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAll());
}
