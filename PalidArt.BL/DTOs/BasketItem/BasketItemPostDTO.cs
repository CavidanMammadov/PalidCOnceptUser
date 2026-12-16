namespace PalidArt.BL.DTOs.Basket;

public class BasketItemPostDTO
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; } = 1;
    public string? AdditionalNotes { get; set; }
}
