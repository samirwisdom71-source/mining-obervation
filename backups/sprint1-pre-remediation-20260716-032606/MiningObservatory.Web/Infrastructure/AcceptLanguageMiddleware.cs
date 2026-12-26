using System.Globalization;

namespace MiningObservatory.Web.Infrastructure;

/// <summary>
/// Maps MVC request culture to Accept-Language header expected by BLL services.
/// </summary>
public class AcceptLanguageMiddleware
{
    private readonly RequestDelegate _next;

    public AcceptLanguageMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var culture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        var acceptLanguage = culture.Equals("ar", StringComparison.OrdinalIgnoreCase) ? "ar" : "en-us";
        context.Request.Headers["Accept-Language"] = acceptLanguage;
        await _next(context);
    }
}

public static class AcceptLanguageMiddlewareExtensions
{
    public static IApplicationBuilder UseAcceptLanguageHeader(this IApplicationBuilder app) =>
        app.UseMiddleware<AcceptLanguageMiddleware>();
}
