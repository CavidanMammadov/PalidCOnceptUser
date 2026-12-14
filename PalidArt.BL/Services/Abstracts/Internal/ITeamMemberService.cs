using PalidArt.BL.DTOs.TeamMember;

namespace PalidArt.BL.Services.Abstracts.Internal;

public interface ITeamMemberService
{
    Task<List<TeamMemberGetAllDto>> GetAll();
}
