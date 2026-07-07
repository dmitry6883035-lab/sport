using System.Net;
using System.Text.RegularExpressions;

namespace SportInMe.Logic.Blogs;

public static partial class BlogRichTextFormatter
{
    [GeneratedRegex(@"https?://(?:www\.)?sportin\.me(?=/Media/)", RegexOptions.IgnoreCase)]
    private static partial Regex LegacyAbsoluteMediaUrlRegex();

    public static string Format(string? html)
    {
        if (string.IsNullOrWhiteSpace(html)) return string.Empty;

        var decoded = WebUtility.HtmlDecode(html);
        return LegacyAbsoluteMediaUrlRegex().Replace(decoded, string.Empty);
    }
}
