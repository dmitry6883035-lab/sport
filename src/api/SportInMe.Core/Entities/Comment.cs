namespace SportInMe.Core.Entities;

public sealed class Comment
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public Guid? RootId { get; set; }
    public Guid UserId { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string Body { get; set; } = string.Empty;
    public CommentType Type { get; set; }
    public bool IsDeleted { get; set; }
    public Comment? Parent { get; set; }
    public Comment? Root { get; set; }
    public ICollection<Comment> Replies { get; set; } = new List<Comment>();
    public ICollection<StoredFile> Files { get; set; } = new List<StoredFile>();
}
