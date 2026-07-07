namespace SportInMe.Core.Entities;

public sealed class LegacyFileInfo
{
    public int Id { get; set; }
    public string FileId { get; set; } = string.Empty;
    public int UserId { get; set; }
    public int CommentId { get; set; }
    public DateTime Date { get; set; }
    public string MimeType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public long ContentLength { get; set; }
}
