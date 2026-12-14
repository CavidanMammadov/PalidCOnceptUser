using PalidArt.Core.Entities.Identity;

namespace PalidArt.Core.Entities;
public class Wishlist
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public ICollection<Product> Products { get; set; } = [];
}

