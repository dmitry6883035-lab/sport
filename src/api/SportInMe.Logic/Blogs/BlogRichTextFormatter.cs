using System.Net;
using System.Text.RegularExpressions;

namespace SportInMe.Logic.Blogs;

public static partial class BlogRichTextFormatter
{
    [GeneratedRegex(@"https?://(?:www\.)?sportin\.me(?=/Media/)", RegexOptions.IgnoreCase)]
    private static partial Regex LegacyAbsoluteMediaUrlRegex();

    [GeneratedRegex(@"<img[^>]+src=[""']([^""']+)[""']", RegexOptions.IgnoreCase)]
    private static partial Regex FirstImageSrcRegex();

    public static string Format(string? html)
    {
        if (string.IsNullOrWhiteSpace(html)) return string.Empty;

        var decoded = WebUtility.HtmlDecode(html);
        return LegacyAbsoluteMediaUrlRegex().Replace(decoded, string.Empty);
    }

    public static string? ExtractFirstImageUrl(string? html)
    {
        if (string.IsNullOrWhiteSpace(html)) return null;

        var decoded = WebUtility.HtmlDecode(html);
        var match = FirstImageSrcRegex().Match(decoded);
        if (!match.Success) return null;

        return LegacyAbsoluteMediaUrlRegex().Replace(match.Groups[1].Value, string.Empty);
    }
}
