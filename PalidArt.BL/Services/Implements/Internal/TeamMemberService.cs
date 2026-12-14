using Microsoft.EntityFrameworkCore;
using PalidArt.BL.DTOs.TeamMember;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.DAL.Context;

namespace PalidArt.BL.Services.Implements.Internal;

public class TeamMemberService : ITeamMemberService
{
    private readonly PalidArtDbContext _context;

    public TeamMemberService(PalidArtDbContext context)
    {
        _context = context;
    }

    public async Task<List<TeamMemberGetAllDto>> GetAll()
    {
        return await _context.TeamMembers
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsActive)
            .OrderBy(x => x.CreatedAt)
            .Select(x => new TeamMemberGetAllDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Position = x.Position,
                ImageUrl = x.ImageUrl
            }).ToListAsync();
    }
}
