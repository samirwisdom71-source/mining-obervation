using MiningObservatory.Web.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace MiningObservatory.TESTX;

public class UatMediaResolverTests : IDisposable
{
    private readonly string _root;
    private readonly PublicMediaResolver _resolver;

    public UatMediaResolverTests()
    {
        _root = Path.Combine(Path.GetTempPath(), "marsad-media-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(_root, "uploads", "company"));
        File.WriteAllText(Path.Combine(_root, "uploads", "company", "logo.png"), "png");

        var env = new FakeWebHostEnvironment { WebRootPath = _root, ContentRootPath = _root };
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>())
            .Build();
        _resolver = new PublicMediaResolver(env, config);
    }

    [Fact]
    public void ResolveImageUrl_NullPath_ReturnsCompanyPlaceholder()
    {
        var url = _resolver.ResolveImageUrl("http://localhost:5143/", PublicMediaKind.Company, null);
        Assert.Equal("/images/placeholders/company.svg", url);
    }

    [Fact]
    public void ResolveImageUrl_EmptyPath_ReturnsPlaceholder()
    {
        var url = _resolver.ResolveImageUrl("http://localhost:5143/", PublicMediaKind.Mineral, "  ");
        Assert.Equal("/images/placeholders/mineral.svg", url);
    }

    [Fact]
    public void ResolveImageUrl_PathTraversal_ReturnsPlaceholder()
    {
        Assert.False(_resolver.IsSafeFileName("../secrets.png"));
        var url = _resolver.ResolveImageUrl("http://localhost:5143/", PublicMediaKind.Study, "../secrets.png");
        Assert.Equal("/images/placeholders/study.svg", url);
    }

    [Fact]
    public void ResolveImageUrl_MissingPhysicalFile_ReturnsPlaceholder()
    {
        var url = _resolver.ResolveImageUrl("http://localhost:5143/", PublicMediaKind.News, "missing.jpg");
        Assert.Equal("/images/placeholders/news.svg", url);
    }

    [Fact]
    public void ResolveImageUrl_ValidPhysicalFile_ReturnsApiUrl()
    {
        var url = _resolver.ResolveImageUrl("http://localhost:5143/", PublicMediaKind.Company, "logo.png");
        Assert.Contains("/api/Static/company", url, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("logo.png", url, StringComparison.Ordinal);
    }

    [Fact]
    public void ResolveImageUrl_UrlEncodedArabicFileName_IsAcceptedWhenPresent()
    {
        var file = "شركة.png";
        File.WriteAllText(Path.Combine(_root, "uploads", "company", file), "x");
        var encoded = Uri.EscapeDataString(file);
        var url = _resolver.ResolveImageUrl("http://localhost:5143/", PublicMediaKind.Company, encoded);
        Assert.Contains("/api/Static/company", url, StringComparison.OrdinalIgnoreCase);
    }

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); } catch { /* ignore */ }
    }

    private sealed class FakeWebHostEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "test";
        public IFileProvider WebRootFileProvider { get; set; } = null!;
        public string WebRootPath { get; set; } = "";
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ContentRootPath { get; set; } = "";
        public IFileProvider ContentRootFileProvider { get; set; } = null!;
    }
}
