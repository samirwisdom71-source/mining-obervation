using MiningObservatory.DAL.Enum;
using MiningObservatory.Web.Services;
using Xunit;

namespace MiningObservatory.TESTX;

/// <summary>
/// Replaces the previous placeholder UnitTest1.Test1 which asserted Assert.Equal(1, 500)
/// and was invalid (not tied to production behavior). Kept as a solution smoke check.
/// </summary>
public class SolutionSmokeTests
{
    [Fact]
    public void FacilityLayerLabels_Smoke()
    {
        Assert.False(string.IsNullOrWhiteSpace(FacilityLayerLabels.Label(FacilityLayerType.Quarry, false)));
        Assert.Equal("kpi-transactions-label", SiteContentService.TransactionsLabelKey);
    }
}
