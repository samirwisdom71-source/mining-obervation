using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;

namespace MiningObservatory.Web.Infrastructure;

/// <summary>Adapts Blazor <see cref="IBrowserFile"/> to <see cref="IFormFile"/> for BLL services.</summary>
public sealed class BrowserFormFile : IFormFile
{
    private readonly IBrowserFile _file;
    private readonly long _maxBytes;

    public BrowserFormFile(IBrowserFile file, long maxBytes = 100_000_000)
    {
        _file = file;
        _maxBytes = maxBytes;
    }

    public string ContentType => _file.ContentType;
    public string ContentDisposition => $"form-data; name=\"file\"; filename=\"{_file.Name}\"";
    public IHeaderDictionary Headers => new HeaderDictionary();
    public long Length => _file.Size;
    public string Name => _file.Name;
    public string FileName => _file.Name;

    public void CopyTo(Stream target) =>
        CopyToAsync(target).GetAwaiter().GetResult();

    public async Task CopyToAsync(Stream target, CancellationToken cancellationToken = default)
    {
        await using var stream = _file.OpenReadStream(_maxBytes, cancellationToken);
        await stream.CopyToAsync(target, cancellationToken);
    }

    public Stream OpenReadStream() =>
        _file.OpenReadStream(_maxBytes);

    public static IFormFile? FromBrowser(IBrowserFile? file, long maxBytes = 100_000_000) =>
        file is null ? null : new BrowserFormFile(file, maxBytes);
}
