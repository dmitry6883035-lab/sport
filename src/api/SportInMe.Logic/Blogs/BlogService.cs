using System.Net;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using SportInMe.ApiContracts.Blogs;
using SportInMe.Data.Db;

namespace SportInMe.Logic.Blogs;

public sealed class BlogService(AppDbContext db)
{
    private const int DefaultPageSize = 50;
    private const int MaxPageSize = 200;

    public async Task<BlogPostDetailDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        var item = await db.LegacyBlogRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);
        return item is null ? null : ToDetailDto(item);
    }

    public async Task<BlogPostDetailDto?> UpdateAsync(int id, UpdateBlogPostRequest request, CancellationToken ct)
    {
        var item = await db.LegacyBlogRecords
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);
        if (item is null) return null;

        item.Title = request.Title.Trim();
        item.Text = request.Text;
        item.IsLocked = request.IsLocked;
        item.LastEditDate = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return ToDetailDto(item);
    }

    public async Task<BlogsListResponse> GetListAsync(string? search, int page, int? pageSize, CancellationToken ct)
    {
        var size = Math.Clamp(pageSize ?? DefaultPageSize, 1, MaxPageSize);
        var currentPage = Math.Max(page, 1);
        var query = db.LegacyBlogRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => EF.Functions.ILike(x.Title, $"%{term}%") || EF.Functions.ILike(x.Text, $"%{term}%"));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.Date)
            .Skip((currentPage - 1) * size)
            .Take(size)
            .ToListAsync(ct);

        return new BlogsListResponse
        {
            Page = currentPage,
            PageSize = size,
            Total = total,
            Posts = items.Select(ToDto).ToList()
        };
    }

    private static BlogPostDetailDto ToDetailDto(Core.Entities.LegacyBlogRecord item) => new()
    {
        Id = item.Id,
        UserId = item.UserId,
        Title = item.Title,
        Text = BlogRichTextFormatter.Format(item.Text),
        Author = $"User {item.UserId}",
        PublishedAt = item.Date,
        LastEditDate = item.LastEditDate,
        IsLocked = item.IsLocked
    };

    private static BlogPostDto ToDto(Core.Entities.LegacyBlogRecord item) => new()
    {
        Id = item.Id,
        Title = item.Title,
        Excerpt = ToExcerpt(item.Text),
        CoverImageUrl = BlogRichTextFormatter.ExtractFirstImageUrl(item.Text),
        Author = $"User {item.UserId}",
        PublishedAt = item.Date,
        IsLocked = item.IsLocked
    };

    private static string ToExcerpt(string? html, int maxLength = 220)
    {
        if (string.IsNullOrWhiteSpace(html)) return string.Empty;
        var decoded = WebUtility.HtmlDecode(html);
        var plain = Regex.Replace(decoded, "<[^>]+>", " ");
        plain = Regex.Replace(plain, @"\s+", " ").Trim();
        if (plain.Length <= maxLength) return plain;
        return plain[..maxLength].TrimEnd() + "…";
    }
}
