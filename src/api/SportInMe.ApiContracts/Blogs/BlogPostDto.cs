namespace SportInMe.ApiContracts.Blogs;

public sealed class BlogPostDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Excerpt { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public string Author { get; set; } = string.Empty;
    public DateTime PublishedAt { get; set; }
    public bool IsLocked { get; set; }
}

public sealed class BlogsListResponse
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Total { get; set; }
    public IReadOnlyList<BlogPostDto> Posts { get; set; } = Array.Empty<BlogPostDto>();
}
