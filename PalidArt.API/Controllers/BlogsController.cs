using Microsoft.AspNetCore.Mvc;
using PalidArt.BL.Services.Abstracts.Internal;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PalidArt.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogsController(IBlogService _service) : ControllerBase
    {
        // GET: api/<BlogsController>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var datas = await _service.GetAllAsync();
            return Ok(datas);
        }
        // GET api/<BlogsController>/5
        [HttpGet("{id}")]
        public  async Task<IActionResult> GetById(Guid id)
        {
            var data = await _service.GetByIdAsync(id);
            return Ok(data);
        }

        [HttpGet("GetWithPagination")]
        public async Task<IActionResult> GetWithPagination(int take, int page)
        {
            var datas = await _service.GetWithPaginationAsync(take, page);
            return Ok(datas);
        }

    }
}
