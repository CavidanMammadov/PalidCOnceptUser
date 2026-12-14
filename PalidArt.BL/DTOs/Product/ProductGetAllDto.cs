namespace PalidArt.BL.DTOs.Product
{
    public class ProductGetAllDto
    {
        public Guid Id { get; set; }
        public Guid CatagoryId { get; set; }
        public string CatagoryName { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountedPrice { get; set; }
        public decimal DisplayPrice { get; set; }
        public string? ImageUrl { get; set; }
    }
}
