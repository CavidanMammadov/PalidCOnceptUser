namespace PalidArt.BL.DTOs.Room;

public class RoomGetByIdDto : RoomGetAllDto
{
    public List<RoomImageGetDto> Images { get; set; } = [];
    public List<RoomHotspotGetDto> Hotspots { get; set; } = [];
}

public class RoomImageGetDto
{
    public Guid Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsPrimary { get; set; }
}

public class RoomHotspotGetDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal ProductPrice { get; set; }
    public decimal? ProductDiscountedPrice { get; set; }
    public decimal ProductDisplayPrice { get; set; }
    public string? ProductImageUrl { get; set; }
    public string Label { get; set; } = string.Empty;
    public decimal X { get; set; }
    public decimal Y { get; set; }
    public string? Description { get; set; }
}
