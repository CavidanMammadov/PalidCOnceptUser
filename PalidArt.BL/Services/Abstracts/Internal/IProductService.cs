using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.DTOs.Product;

namespace PalidArt.BL.Services.Abstracts.Internal
{
    public interface IProductService
    {
        Task<List<ProductGetAllDto>> GetAllProductsAsync(string langCode = "az");

        Task<Response<List<ProductGetAllDto>>> GetAllCatagoryProductsAsync(
            ProductFilterDTO filter,
            string langCode = "az",
            CancellationToken cancellationToken = default);

        Task<ProductGetDTO?> GetProductByIdAsync(Guid id, string langCode = "az");

        Task<List<ProductGetAllDto>> GetWithPagination(int take, int page, string langCode = "az");
    }
}