using MiningObservatory.Web.Infrastructure;
using Xunit;

namespace MiningObservatory.TESTX;

public class Sprint3PublicRichTextTests
{
    [Fact]
    public void Sanitize_RemovesScriptAndEventHandlers()
    {
        var input = "<p onclick=\"alert(1)\">Hello</p><script>alert(1)</script><img src=x onerror=alert(1)>";
        var output = PublicRichText.Sanitize(input);
        Assert.DoesNotContain("script", output, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("onclick", output, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("onerror", output, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<img", output, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("<p>", output);
        Assert.Contains("Hello", output);
    }

    [Fact]
    public void Sanitize_BlocksJavascriptLinks_KeepsHttps()
    {
        var bad = "<a href=\"javascript:alert(1)\">x</a>";
        var good = "<a href=\"https://example.com\">ok</a>";
        Assert.Contains("href=\"#\"", PublicRichText.Sanitize(bad));
        Assert.Contains("https://example.com", PublicRichText.Sanitize(good));
        Assert.Contains("rel=\"noopener\"", PublicRichText.Sanitize(good));
    }

    [Fact]
    public void Sanitize_RemovesIframeObjectEmbed()
    {
        var input = "<p>Safe</p><iframe src=\"https://evil\"></iframe><object></object><embed>";
        var output = PublicRichText.Sanitize(input);
        Assert.DoesNotContain("iframe", output, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("object", output, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("<p>", output);
        Assert.Contains("Safe", output);
    }

    [Fact]
    public void Sanitize_KeepsHeadingsListsTablesStrong()
    {
        var input = "<h2>T</h2><ul><li><strong>A</strong></li></ul><table><tr><td>1</td></tr></table>";
        var output = PublicRichText.Sanitize(input);
        Assert.Contains("<h2>", output);
        Assert.Contains("<ul>", output);
        Assert.Contains("<strong>", output);
        Assert.Contains("<table>", output);
        Assert.Contains("<td>", output);
    }

    [Fact]
    public void PlainText_StripsTagsAndTruncates()
    {
        var text = PublicRichText.PlainText("<p>Hello <b>world</b></p>", 8);
        Assert.StartsWith("Hello", text);
        Assert.EndsWith("...", text);
    }
}
