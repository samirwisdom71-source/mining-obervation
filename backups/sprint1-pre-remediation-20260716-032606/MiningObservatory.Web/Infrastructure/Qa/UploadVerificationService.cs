using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.Enums;
using MiningObservatory.BLL.Helpers;
using MiningObservatory.Web.Infrastructure.Upload;

namespace MiningObservatory.Web.Infrastructure.Qa;

public sealed class UploadFolderStatus
{
    public string Folder { get; init; } = "";
    public string PhysicalPath { get; init; } = "";
    public bool Exists { get; init; }
    public bool Writable { get; init; }
}

public sealed class UploadVerificationReport
{
    public PortalUploadOptions Limits { get; init; } = new();
    public IReadOnlyList<UploadFolderStatus> Folders { get; init; } = [];
}

public interface IUploadVerificationService
{
    UploadVerificationReport BuildReport();
}

public sealed class UploadVerificationService : IUploadVerificationService
{
    private readonly IWebHostEnvironment _env;
    private readonly PortalUploadOptions _options;

    public UploadVerificationService(IWebHostEnvironment env, IOptions<PortalUploadOptions> options)
    {
        _env = env;
        _options = options.Value;
    }

    public UploadVerificationReport BuildReport()
    {
        var folders = Enum.GetValues<UploadFolder>().Select(f =>
        {
            var relative = HelperFile.GetFolderPath(f);
            var physical = Path.Combine(_env.WebRootPath ?? "", relative);
            var exists = Directory.Exists(physical);
            var writable = exists && CanWrite(physical);
            return new UploadFolderStatus
            {
                Folder = relative,
                PhysicalPath = physical,
                Exists = exists,
                Writable = writable
            };
        }).ToList();

        return new UploadVerificationReport { Limits = _options, Folders = folders };
    }

    private static bool CanWrite(string path)
    {
        try
        {
            var test = Path.Combine(path, $".write-test-{Guid.NewGuid():N}");
            File.WriteAllText(test, "ok");
            File.Delete(test);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
