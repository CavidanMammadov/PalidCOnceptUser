namespace PalidArt.BL.DTOs.Product;

public class ProductPutDTO
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountedPrice { get; set; }
    public string? ImageUrl { get; set; }
    public Guid CategoryId { get; set; }
}
