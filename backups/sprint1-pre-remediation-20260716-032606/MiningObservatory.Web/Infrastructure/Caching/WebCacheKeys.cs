namespace MiningObservatory.Web.Infrastructure.Caching;

public static class WebCacheKeys
{
    public static string Section(string staticId) => $"web:section:{staticId}";
    public static string PageHeader(string pageId) => $"web:pageheader:{pageId}";
    public static string PublicHome(string culture) => $"web:public:home:{culture}";
}
