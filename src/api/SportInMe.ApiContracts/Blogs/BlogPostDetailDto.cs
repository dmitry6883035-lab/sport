namespace SportInMe.ApiContracts.Blogs;

public sealed class BlogPostDetailDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime PublishedAt { get; set; }
    public DateTime? LastEditDate { get; set; }
    public bool IsLocked { get; set; }
}

public sealed class UpdateBlogPostRequest
{
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool IsLocked { get; set; }
}
