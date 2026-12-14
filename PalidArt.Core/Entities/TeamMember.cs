using PalidArt.Core.Entities.Common;

namespace PalidArt.Core.Entities;

public class TeamMember : AuditableEntity
{
    public string FullName { get; set; } = null!;
    public string Position { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
}
