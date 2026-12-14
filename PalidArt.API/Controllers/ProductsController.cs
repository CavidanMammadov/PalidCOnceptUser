using Microsoft.AspNetCore.Mvc;
using PalidArt.BL.DTOs.Product;
using PalidArt.BL.Services.Abstracts.Internal;

namespace PalidArt.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductService _service) : ControllerBase
    {
        // Header-dən "Accept-Language" (məs: "az", "en") oxuyur, yoxdursa "az" qaytarır
        private string CurrentLangCode => 
            Request.Headers["Accept-Language"].ToString().Split(',').FirstOrDefault()?.Trim() is { Length: > 0 } lang 
                ? lang 
                : "az";

        // GET: api/Products?lang=az
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? lang)
        {
            var selectedLang = !string.IsNullOrWhiteSpace(lang) ? lang : CurrentLangCode;
            var datas = await _service.GetAllProductsAsync(selectedLang);
            return Ok(datas);
        }

        // GET api/Products/guid-id?lang=az
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, [FromQuery] string? lang)
        {
            var selectedLang = !string.IsNullOrWhiteSpace(lang) ? lang : CurrentLangCode;
            var data = await _service.GetProductByIdAsync(id, selectedLang);
            
            if (data == null)
                return NotFound(new { message = "Məhsul tapılmadı." });

            return Ok(data);
        }

        // GET api/Products/GetWithPagination?take=10&page=1&lang=az
        [HttpGet("GetWithPagination")]
        public async Task<IActionResult> GetWithPagination([FromQuery] int take, [FromQuery] int page, [FromQuery] string? lang)
        {
            var selectedLang = !string.IsNullOrWhiteSpace(lang) ? lang : CurrentLangCode;
            var datas = await _service.GetWithPagination(take, page, selectedLang);
            return Ok(datas);
        }

        // GET api/Products/category-products?CategoryId=guid-id&lang=az
        /* public async Task<IActionResult> GetAllCategoryProducts(
             [FromQuery] ProductFilterDTO filter,
             [FromQuery] string? lang,
             CancellationToken cancellationToken)
         {
             var selectedLang = !string.IsNullOrWhiteSpace(lang) ? lang : CurrentLangCode;
             var result = await _service.GetAllCatagoryProductsAsync(filter, selectedLang, cancellationToken);
             return Ok(result);
         }*/
        [HttpGet("category-products")]
        public async Task<IActionResult> GetAllCategoryProducts(
    [FromQuery] Guid? categoryId,
    [FromQuery] decimal? minPrice,
    [FromQuery] decimal? maxPrice,
    [FromQuery] string? search,
    [FromQuery] ProductSortType sortBy = ProductSortType.Default,
    [FromQuery] string? lang = null,
    CancellationToken cancellationToken = default)
        {
            var selectedLang = !string.IsNullOrWhiteSpace(lang) ? lang : CurrentLangCode;

            var filter = new ProductFilterDTO
            {
                CategoryId = categoryId,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Search = search,
                SortBy = sortBy
            };

            var result = await _service.GetAllCatagoryProductsAsync(filter, selectedLang, cancellationToken);
            return Ok(result);
        }

    }
}
