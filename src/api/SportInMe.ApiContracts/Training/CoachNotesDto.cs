namespace SportInMe.ApiContracts.Training;

public sealed class CoachNoteDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid CreatorId { get; set; }
    public DateOnly Start { get; set; }
    public DateOnly? End { get; set; }
    public int NoteType { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool NeedsAttention { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class SaveCoachNoteRequest
{
    public DateOnly Start { get; set; }
    public DateOnly? End { get; set; }
    public int NoteType { get; set; }
    public string Message { get; set; } = string.Empty;
}
