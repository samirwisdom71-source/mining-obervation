using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MiningObservatory.BLL.Helpers;
using MiningObservatory.BLL.Enums;

namespace MiningObservatory.Web.Infrastructure.Health;

public sealed class UploadStorageHealthCheck : IHealthCheck
{
    private static readonly UploadFolder[] RequiredFolders =
    [
        UploadFolder.news, UploadFolder.minerals, UploadFolder.company,
        UploadFolder.study, UploadFolder.Maps, UploadFolder.investmentOpportunities,
        UploadFolder.HeroSection, UploadFolder.user
    ];

    private readonly IWebHostEnvironment _env;

    public UploadStorageHealthCheck(IWebHostEnvironment env) => _env = env;

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var root = _env.WebRootPath;
        if (string.IsNullOrEmpty(root))
            return Task.FromResult(HealthCheckResult.Unhealthy("WebRootPath is not set."));

        var missing = new List<string>();
        foreach (var folder in RequiredFolders)
        {
            var path = Path.Combine(root, HelperFile.GetFolderPath(folder));
            if (!Directory.Exists(path))
                missing.Add(HelperFile.GetFolderPath(folder));
        }

        if (missing.Count == 0)
            return Task.FromResult(HealthCheckResult.Healthy("All upload folders exist under wwwroot."));

        return Task.FromResult(HealthCheckResult.Degraded(
            $"Missing upload folders (will be created on first upload): {string.Join(", ", missing)}"));
    }
}
