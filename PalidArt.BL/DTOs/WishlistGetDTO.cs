using PalidArt.BL.DTOs.Product;

namespace PalidArt.BL.DTOs;

public class WishlistGetDTO
{
    public Guid Id { get; set; }
    public List<ProductGetDTO> Products { get; set; } = [];
}