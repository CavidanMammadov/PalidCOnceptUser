namespace PalidArt.API.Extensions;

public static class GuestIdentity
{
    private const string CookieKey = "X-Guest-Id";

    public static string? GetGuestId(this HttpRequest request)
        => request.Cookies.TryGetValue(CookieKey, out var id) && !string.IsNullOrWhiteSpace(id) ? id : null;

    public static string GetOrCreateGuestId(this HttpContext context)
    {
        if (context.Request.GetGuestId() is { } existing)
            return existing;

        var guestId = Guid.NewGuid().ToString();
        var https = context.Request.IsHttps;

        context.Response.Cookies.Append(CookieKey, guestId, new CookieOptions
        {
            HttpOnly = true,
            // Front və API fərqli domendə olanda cookie yalnız SameSite=None + Secure ilə gedir
            Secure = https,
            SameSite = https ? SameSiteMode.None : SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddDays(30)
        });

        return guestId;
    }
}
