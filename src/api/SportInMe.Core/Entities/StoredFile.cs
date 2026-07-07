namespace SportInMe.Core.Entities;

public sealed class StoredFile
{
    public Guid Id { get; set; }
    public string StorageKey { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public Guid? CommentId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string MimeType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public long ContentLength { get; set; }
    public StoredFileType FileType { get; set; } = StoredFileType.File;
    public byte[]? Body { get; set; }
    public Comment? Comment { get; set; }
}
