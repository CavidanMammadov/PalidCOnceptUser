using Microsoft.AspNetCore.Http;

namespace PalidArt.BL.Common.Helpers;

public static class RequestLanguage
{
    /// <summary>?lang= parametri, yoxdursa Accept-Language; standart "az".</summary>
    public static string Get(IHttpContextAccessor accessor)
    {
        var request = accessor.HttpContext?.Request;
        var lang = request?.Query["lang"].ToString();
        if (string.IsNullOrWhiteSpace(lang))
            lang = request?.Headers.AcceptLanguage.ToString().Split(',')[0];

        return string.IsNullOrWhiteSpace(lang) ? "az" : lang.Split('-', ';')[0].Trim().ToLower();
    }
}
