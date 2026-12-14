using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.BL.DTOs.ContactInfo;
public class ContactInfoGetDTO
{
    public Guid Id { get; set; }
    public List<string> PhoneNumber { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Address { get; set; }
    public List<string>? InstagramLink { get; set; }
    public string? FacebookLink { get; set; }
    public string? LinkedInLink { get; set; }
    public string? YoutubeLink { get; set; }
}
