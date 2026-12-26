using Microsoft.AspNetCore.Components.Forms;

namespace MiningObservatory.Web.Services.Portal;

public interface IPortalHeroVideoService
{
    string GetStreamUrl(string apiBaseUrl);
    Task<(bool Success, string? Error)> UploadAsync(IBrowserFile file, CancellationToken cancellationToken = default);
}
