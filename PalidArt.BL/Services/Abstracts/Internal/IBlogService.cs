using PalidArt.BL.DTOs.Blog;

namespace PalidArt.BL.Services.Abstracts.Internal
{
    public interface IBlogService
    {
        Task<List<BlogGetAllDto>> GetAllAsync();
        Task<List<BlogGetAllDto>> GetWithPaginationAsync(int take, int page);
        Task<BlogGetById> GetByIdAsync(Guid id);
    }
}
