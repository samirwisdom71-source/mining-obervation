using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace MiningObservatory.Web.Controllers;

/// <summary>Sets UI culture cookie and redirects back (persists language across navigation).</summary>
[Route("culture")]
public class CultureController : Controller
{
    [HttpGet("set")]
    public IActionResult Set(string culture, string? returnUrl)
    {
        culture = culture?.Equals("en", StringComparison.OrdinalIgnoreCase) == true ? "en" : "ar";

        if (string.IsNullOrWhiteSpace(returnUrl) || !Url.IsLocalUrl(returnUrl))
            returnUrl = "/";

        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true,
                Path = "/",
                HttpOnly = false
            });

        return LocalRedirect(returnUrl);
    }
}
