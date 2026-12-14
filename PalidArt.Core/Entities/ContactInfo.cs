using PalidArt.Core.Entities.Common;

namespace PalidArt.Core.Entities;

public class ContactInfo : BaseEntity
{
    public List<string> PhoneNumbers { get; set; } = new();
    public string Email { get; set; } = null!;
    public string? Address { get; set; }
    public List<string>? InstagramLink { get; set; }
    public string? FacebookLink { get; set; }
    public string? LinkedInLink { get; set; }
    public string? YoutubeLink { get; set; }
}
