using System.Globalization;
using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Options;
using MiningObservatory.BLL.DTOs.Configration;
using MiningObservatory.Web.Areas.Public.Controllers;
using MiningObservatory.Web.Services.Search;
using MiningObservatory.Web.ViewModels.Public;

namespace MiningObservatory.TESTX;

/// <summary>
/// Sprint 4.1 — SRCH-01: Search page culture isolation (no cross-culture response cache).
/// </summary>
public class Sprint41SearchCultureTests
{
    private sealed class FakeSearch : IAlgoliaSearchService
    {
        public bool IsConfigured => true;
        public Task<IReadOnlyList<AlgoliaHitViewModel>> SearchAsync(string query, int maxHits, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<AlgoliaHitViewModel>>(Array.Empty<AlgoliaHitViewModel>());
    }

    private sealed class StubUrlHelper : IUrlHelper
    {
        public ActionContext ActionContext { get; } = new() { HttpContext = new DefaultHttpContext() };
        public string Action(UrlActionContext actionContext) => "/Public/Search";
        public string Content(string? contentPath) => contentPath ?? "";
        public bool IsLocalUrl(string? url) => true;
        public string Link(string? routeName, object? values) => routeName ?? "";
        public string RouteUrl(UrlRouteContext routeContext) => routeContext.RouteName ?? "";
    }

    private static SearchController CreateController(string uiCulture)
    {
        var culture = new CultureInfo(uiCulture);
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.CurrentCulture = culture;

        var controller = new SearchController(Options.Create(new AppSettings { ApiUrl = "http://localhost/" }), new FakeSearch())
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
            Url = new StubUrlHelper()
        };
        return controller;
    }

    [Theory]
    [InlineData("ar", true, "نتائج البحث")]
    [InlineData("en", false, "Search results")]
    public async Task Search_Index_UsesCurrentUiCultureForChrome(string uiCulture, bool expectedRtl, string expectedTitle)
    {
        var controller = CreateController(uiCulture);
        var result = await controller.Index("mining", CancellationToken.None);
        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<SearchResultsViewModel>(view.Model);

        Assert.Equal(expectedRtl, model.IsRtl);
        Assert.Equal(expectedTitle, view.ViewData["Title"]);
    }

    [Fact]
    public async Task Search_Index_EmptyQuery_UsesCultureSpecificEmptyState()
    {
        var arView = Assert.IsType<ViewResult>(await CreateController("ar").Index(null, CancellationToken.None));
        Assert.IsType<SearchResultsViewModel>(arView.Model!);
        Assert.Equal("نتائج البحث", arView.ViewData["Title"]);

        var enView = Assert.IsType<ViewResult>(await CreateController("en").Index("", CancellationToken.None));
        var enModel = Assert.IsType<SearchResultsViewModel>(enView.Model!);
        Assert.False(enModel.IsRtl);
        Assert.Equal("Search results", enView.ViewData["Title"]);
    }

    [Fact]
    public void Search_Index_HasNoCrossCultureResponseCache()
    {
        var method = typeof(SearchController).GetMethod("Index");
        Assert.NotNull(method);
        var attr = method!.GetCustomAttributes(typeof(ResponseCacheAttribute), inherit: true)
            .Cast<ResponseCacheAttribute>()
            .Single();
        Assert.True(attr.NoStore || attr.Duration == 0, "Search Index must not store cross-culture HTML");
        Assert.Equal(ResponseCacheLocation.None, attr.Location);
    }

    [Fact]
    public void Search_Index_ResponseCache_DoesNotVaryByQueryOnly()
    {
        var method = typeof(SearchController).GetMethod("Index");
        Assert.NotNull(method);
        var attr = method!.GetCustomAttributes(typeof(ResponseCacheAttribute), inherit: true)
            .Cast<ResponseCacheAttribute>()
            .Single();
        var keys = attr.VaryByQueryKeys;
        var variesByQOnly = keys is { Length: 1 } && keys[0] == "q";
        Assert.False(variesByQOnly && attr.Duration > 0 && !attr.NoStore);
    }

    [Theory]
    [InlineData("ar")]
    [InlineData("en")]
    public async Task Search_Index_RepeatedCalls_PreserveCulture(string uiCulture)
    {
        for (var i = 0; i < 3; i++)
        {
            var view = Assert.IsType<ViewResult>(await CreateController(uiCulture).Index("mining", CancellationToken.None));
            var model = Assert.IsType<SearchResultsViewModel>(view.Model!);
            Assert.Equal(uiCulture == "ar", model.IsRtl);
        }
    }

    [Fact]
    public async Task Search_Suggest_ReturnsJsonWithoutError()
    {
        var result = await CreateController("en").Suggest("test", CancellationToken.None);
        Assert.IsType<JsonResult>(result);
    }
}
