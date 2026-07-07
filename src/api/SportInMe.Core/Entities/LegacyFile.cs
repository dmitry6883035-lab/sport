namespace SportInMe.Core.Entities;

public sealed class LegacyFile
{
    public int Id { get; set; }
    public string Extension { get; set; } = string.Empty;
    public byte[] Body { get; set; } = Array.Empty<byte>();
}
