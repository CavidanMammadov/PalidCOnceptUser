namespace PalidArt.BL.DTOs.Basket;

public class BasketGetDTO
{
    public Guid Id { get; set; }
    public List<BasketItemGetDTO> Items { get; set; } = new();
    public decimal GrandTotal { get; set; }
}