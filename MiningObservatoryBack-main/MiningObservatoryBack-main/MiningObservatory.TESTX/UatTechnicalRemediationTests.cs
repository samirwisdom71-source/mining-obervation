using MiningObservatory.Web.Infrastructure;
using Xunit;

namespace MiningObservatory.TESTX;

public class UatLocalizationTests
{
    [Theory]
    [InlineData(true, "شركة", "Company", "شركة")]
    [InlineData(false, "شركة", "Company", "Company")]
    [InlineData(true, "", "Company", "Company")]
    [InlineData(false, "شركة", "", "شركة")]
    public void Pick_UsesCultureWithExplicitFallback(bool isRtl, string ar, string en, string expected)
    {
        Assert.Equal(expected, PublicLocalizedText.Pick(isRtl, ar, en));
    }

    [Fact]
    public void Pick_NoFallbackWhenDisabled()
    {
        Assert.Equal(string.Empty, PublicLocalizedText.Pick(false, "عربي", null, allowCrossLanguageFallback: false));
    }
}

public class UatPublicRichTextEncodingTests
{
    [Fact]
    public void Sanitize_DecodesDoubleEncodedHtml()
    {
        var input = "&lt;p&gt;مرحبا&lt;/p&gt;";
        var output = PublicRichText.Sanitize(input);
        Assert.Contains("<p>", output);
        Assert.Contains("مرحبا", output);
    }

    [Fact]
    public void Sanitize_BlocksScriptInDecodedHtml()
    {
        var input = "&lt;script&gt;alert(1)&lt;/script&gt;&lt;p&gt;Safe&lt;/p&gt;";
        var output = PublicRichText.Sanitize(input);
        Assert.DoesNotContain("script", output, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Safe", output);
    }
}
