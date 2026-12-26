using System.Net;
using System.Text.RegularExpressions;

namespace MiningObservatory.Web.Infrastructure;

public static partial class PublicRichText
{
    private static readonly HashSet<string> AllowedTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "p", "br", "strong", "b", "em", "i", "u", "ul", "ol", "li",
        "h2", "h3", "h4", "blockquote", "table", "thead", "tbody", "tr",
        "th", "td", "a"
    };

    public static string Sanitize(string? html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return string.Empty;

        html = NormalizeEncodedHtml(html);

        var withoutScripts = ScriptLikeRegex().Replace(html, string.Empty);
        return TagRegex().Replace(withoutScripts, match =>
        {
            var slash = match.Groups["slash"].Value;
            var tag = match.Groups["tag"].Value;
            if (!AllowedTags.Contains(tag))
                return string.Empty;

            if (!string.IsNullOrEmpty(slash))
                return $"</{tag.ToLowerInvariant()}>";

            if (tag.Equals("a", StringComparison.OrdinalIgnoreCase))
            {
                var hrefMatch = HrefRegex().Match(match.Value);
                if (!hrefMatch.Success)
                    return "<a>";

                var href = WebUtility.HtmlDecode(hrefMatch.Groups["url"].Value);
                if (!Uri.TryCreate(href, UriKind.RelativeOrAbsolute, out var uri))
                    return "<a>";

                var safeHref = uri.IsAbsoluteUri
                    ? (uri.Scheme is "http" or "https" or "mailto" ? href : "#")
                    : href;
                return $"<a href=\"{WebUtility.HtmlEncode(safeHref)}\" target=\"_blank\" rel=\"noopener\">";
            }

            return $"<{tag.ToLowerInvariant()}>";
        });
    }

    public static string PlainText(string? html, int maxLength = 200)
    {
        var text = WebUtility.HtmlDecode(TagRegex().Replace(html ?? string.Empty, " "))
            .Replace("\r", " ")
            .Replace("\n", " ");
        text = WhitespaceRegex().Replace(text, " ").Trim();
        return text.Length <= maxLength ? text : text[..maxLength] + "...";
    }

    private static string NormalizeEncodedHtml(string html)
    {
        var decoded = WebUtility.HtmlDecode(html);
        if (!ReferenceEquals(decoded, html) && decoded.Contains('<', StringComparison.Ordinal))
            return decoded;

        if (html.Contains("&lt;", StringComparison.OrdinalIgnoreCase)
            && html.Contains("&gt;", StringComparison.OrdinalIgnoreCase))
            return WebUtility.HtmlDecode(html);

        return html;
    }

    [GeneratedRegex("<\\s*(?<slash>/?)\\s*(?<tag>[a-zA-Z0-9]+)(?<attrs>[^>]*)>", RegexOptions.Compiled)]
    private static partial Regex TagRegex();

    [GeneratedRegex("<\\s*(script|style|iframe|object|embed)[^>]*>.*?<\\s*/\\s*\\1\\s*>", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled)]
    private static partial Regex ScriptLikeRegex();

    [GeneratedRegex("href\\s*=\\s*[\"'](?<url>[^\"']+)[\"']", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex HrefRegex();

    [GeneratedRegex("\\s+", RegexOptions.Compiled)]
    private static partial Regex WhitespaceRegex();
}
