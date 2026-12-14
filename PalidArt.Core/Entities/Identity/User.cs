using PalidArt.Core.Entities.Common;

namespace PalidArt.Core.Entities.Identity;

public class User : AuditableEntity
{
    public string? UserName { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiredAt { get; set; }
}