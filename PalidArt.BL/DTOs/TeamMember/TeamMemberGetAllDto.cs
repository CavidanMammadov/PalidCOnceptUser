namespace PalidArt.BL.DTOs.TeamMember;

public class TeamMemberGetAllDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Position { get; set; } = null!;
    public string? ImageUrl { get; set; }
}
