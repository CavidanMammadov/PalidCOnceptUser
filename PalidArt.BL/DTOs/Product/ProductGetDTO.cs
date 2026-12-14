namespace PalidArt.BL.DTOs.Product;

public class ProductGetDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountedPrice { get; set; }
    public decimal DisplayPrice { get; set; }
    public string? ImageUrl { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public bool IsInWishlist { get; set; }
    public List<ProductImageDTO> Images { get; set; } = new List<ProductImageDTO>();
}
