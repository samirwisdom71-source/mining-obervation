namespace MiningObservatory.Web.Infrastructure;

public interface IPublicMediaResolver
{
    string ResolveImageUrl(string apiBaseUrl, PublicMediaKind kind, string? fileName);

    bool IsSafeFileName(string? fileName);
}
