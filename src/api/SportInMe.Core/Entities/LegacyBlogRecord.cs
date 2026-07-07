namespace SportInMe.Core.Entities;

public sealed class LegacyBlogRecord
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool IsLocked { get; set; }
    public DateTime Date { get; set; }
    public bool IsDeleted { get; set; }
    public int CommentId { get; set; }
    public DateTime? LastEditDate { get; set; }
    public int? MeetingId { get; set; }
}
