namespace SportInMe.Core.Entities;

public sealed class CoachNote
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid CreatorId { get; set; }
    public DateOnly Start { get; set; }
    public DateOnly? End { get; set; }
    public Guid? CommentRootId { get; set; }
    public string Message { get; set; } = string.Empty;
    public CoachNoteType Type { get; set; } = CoachNoteType.Message;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public Comment? CommentRoot { get; set; }
}
