using System.Security.Claims;

namespace PalidArt.BL.Services.Abstracts.Internal;
public interface ICurrentUserService
{
    bool IsAuthenticated { get; }
    string? UserId { get; }
    string? Email { get; }
    string? FullName { get; }
    ClaimsPrincipal Principal { get; }
}

