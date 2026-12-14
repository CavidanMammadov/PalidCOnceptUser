using PalidArt.Core.Entities.Common;

namespace PalidArt.Core.Entities.Identity;

public class RefreshToken : AuditableEntity
{
    public string Token { get; set; } = string.Empty;
    public Guid UserId  { get; set; }
    public DateTime TokenExpireTime { get; set; }
    public bool TokenIsRevoked { get; set; }
    public User User { get; set; } = null!;
}
