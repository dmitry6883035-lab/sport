namespace SportInMe.Core.Entities;

public sealed class LegacyMedia
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? GPSLongitude { get; set; }
    public string? GPSLatitude { get; set; }
    public int UserId { get; set; }
    public int? CommentId { get; set; }
    public int FileInfoId { get; set; }
    public int? AlbumId { get; set; }
}
