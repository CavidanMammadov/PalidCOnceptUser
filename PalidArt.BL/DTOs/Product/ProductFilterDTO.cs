namespace PalidArt.BL.DTOs.Product;
public class ProductFilterDTO
{
    public Guid? CategoryId { get; set; }

    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    public string? Search { get; set; }

    public ProductSortType SortBy { get; set; } = ProductSortType.Default;
}

    public enum ProductSortType
    {
        Default = 0,   // ən yenilər birinci (CreatedAt desc)
        NameAsc = 1,   // A-Z
        NameDesc = 2   // Z-A
    }
