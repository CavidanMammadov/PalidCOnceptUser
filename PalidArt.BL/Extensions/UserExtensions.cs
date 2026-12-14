using System.Security.Claims;
using PalidArt.Core.Entities.Identity;

namespace PalidArt.BL.Extensions;

public static class UserExtensions
{
    public static List<Claim> GetUserClaims(this User user)
    {
        List<Claim> claims = new()
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
            new Claim(ClaimTypes.Name, user.FullName ?? user.UserName ?? string.Empty),
            new Claim(ClaimTypes.MobilePhone, user.PhoneNumber ?? string.Empty)
        };

        return claims;
    }
}