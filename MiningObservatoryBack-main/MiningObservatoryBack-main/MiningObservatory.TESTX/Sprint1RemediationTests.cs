using MiningObservatory.DAL.Enum;
using MiningObservatory.DAL.Helper;
using MiningObservatory.Web.Services;
using Xunit;

namespace MiningObservatory.TESTX;

public class Sprint1RemediationTests
{
    [Theory]
    [InlineData(FacilityLayerType.MiningSector, true, "قطاع تعديني")]
    [InlineData(FacilityLayerType.Quarry, false, "Quarry")]
    [InlineData(FacilityLayerType.Factory, false, "Factory")]
    [InlineData(FacilityLayerType.Unspecified, true, "غير مصنّف")]
    public void FacilityLayerLabels_AreLocalized(FacilityLayerType type, bool isRtl, string expected)
    {
        Assert.Equal(expected, FacilityLayerLabels.Label(type, isRtl));
    }

    [Fact]
    public void ContentKeys_AreStable()
    {
        Assert.Equal("about-observatory-image", SiteContentService.AboutObservatoryImageKey);
        Assert.Equal("kpi-transactions-label", SiteContentService.TransactionsLabelKey);
        Assert.Equal("about-observatory-heading", SiteContentService.AboutHeadingKey);
        Assert.Equal("about-mining-sector", SiteContentService.AboutMiningSectorKey);
        Assert.Equal("about-fnrc", SiteContentService.AboutFnrcKey);
        Assert.False(string.IsNullOrWhiteSpace(SiteContentService.DefaultAboutMiningSector().DescriptionEn));
        Assert.False(string.IsNullOrWhiteSpace(SiteContentService.DefaultAboutFnrc().DescriptionAr));
    }

    [Fact]
    public void CmsSchemaBootstrap_Sql_IsIdempotentAndTargetsProductionGap()
    {
        Assert.Contains("IF OBJECT_ID(N'dbo.SiteContentAssets', N'U') IS NULL", CmsSchemaBootstrap.EnsureSql);
        Assert.Contains("IF OBJECT_ID(N'dbo.UiLabelSettings', N'U') IS NULL", CmsSchemaBootstrap.EnsureSql);
        Assert.Contains("IF COL_LENGTH(N'dbo.MetricCards', N'CategoryCode') IS NULL", CmsSchemaBootstrap.EnsureSql);
        Assert.Contains("IF COL_LENGTH(N'dbo.MetricCards', N'DisplayOrder') IS NULL", CmsSchemaBootstrap.EnsureSql);
        Assert.Contains("IF COL_LENGTH(N'dbo.MetricCards', N'IsActive') IS NULL", CmsSchemaBootstrap.EnsureSql);
        Assert.Contains("IF COL_LENGTH(N'dbo.Companies', N'LayerType') IS NULL", CmsSchemaBootstrap.EnsureSql);
        Assert.Contains("about-observatory-image", CmsSchemaBootstrap.EnsureSql);
        Assert.Contains("kpi-transactions-label", CmsSchemaBootstrap.EnsureSql);
        Assert.DoesNotContain("DROP TABLE", CmsSchemaBootstrap.EnsureSql, StringComparison.OrdinalIgnoreCase);
    }
}
