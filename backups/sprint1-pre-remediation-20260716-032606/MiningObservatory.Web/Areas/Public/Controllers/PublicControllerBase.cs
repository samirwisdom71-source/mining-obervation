using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;

namespace MiningObservatory.Web.Areas.Public.Controllers;

[Area("Public")]
public abstract class PublicControllerBase : Controller
{
    protected string ApiBaseUrl => AppSettings.ApiUrl ?? string.Empty;
    protected bool IsRtl => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";

    protected AppSettings AppSettings { get; }

    protected PublicControllerBase(IOptions<AppSettings> appSettings)
    {
        AppSettings = appSettings.Value;
    }
}
