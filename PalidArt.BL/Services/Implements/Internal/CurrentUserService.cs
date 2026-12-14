using Microsoft.AspNetCore.Http;
using PalidArt.BL.Services.Abstracts.Internal;
using System.Security.Claims;
using UC = PalidArt.BL.Common.Authorization.UserClaims;

namespace PalidArt.BL.Services.Implements.Internal;
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool IsAuthenticated => Principal.Identity?.IsAuthenticated == true;

    public string? UserId => Find(UC.Id, ClaimTypes.NameIdentifier);
    public string? Email => Find(UC.Email, ClaimTypes.Email);
    public string? FullName => Find(UC.FullName, ClaimTypes.Name);

    public ClaimsPrincipal Principal =>
        _httpContextAccessor.HttpContext?.User ?? new ClaimsPrincipal(new ClaimsIdentity());

    private string? Find(params string[] types)
    {
        var claims = Principal.Claims;
        foreach (var t in types)
        {
            var claim = claims.FirstOrDefault(c => string.Equals(c.Type, t, StringComparison.OrdinalIgnoreCase));
            if (claim != null)
                return claim.Value;
        }

        var fallbackTypes = new[] { ClaimTypes.NameIdentifier, ClaimTypes.Email, ClaimTypes.Name };
        foreach (var t in fallbackTypes)
        {
            var claim = claims.FirstOrDefault(c => string.Equals(c.Type, t, StringComparison.OrdinalIgnoreCase));
            if (claim != null)
                return claim.Value;
        }

        return null;
    }
}

