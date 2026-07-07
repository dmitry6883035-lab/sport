using Microsoft.EntityFrameworkCore;
using SportInMe.ApiContracts.Training;
using SportInMe.Core.Entities;
using SportInMe.Data.Db;

namespace SportInMe.Logic.Training;

public sealed class CoachNotesService(AppDbContext db)
{
    public async Task<List<CoachNoteDto>> GetRangeAsync(Guid userId, DateOnly start, DateOnly end, Guid currentUserId, CancellationToken ct)
    {
        var notes = await db.CoachNotes
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.Start <= end && (x.End ?? x.Start) >= start)
            .OrderBy(x => x.Start)
            .ThenBy(x => x.CreatedAt)
            .ToListAsync(ct);

        var rootIds = notes.Where(x => x.CommentRootId.HasValue).Select(x => x.CommentRootId!.Value).ToArray();
        var lastComments = await db.Comments
            .AsNoTracking()
            .Where(x => x.RootId.HasValue && rootIds.Contains(x.RootId.Value) && !x.IsDeleted)
            .GroupBy(x => x.RootId!.Value)
            .Select(g => g.OrderByDescending(x => x.Date).First())
            .ToListAsync(ct);

        return notes.Select(note =>
        {
            var last = note.CommentRootId.HasValue
                ? lastComments.FirstOrDefault(x => x.RootId == note.CommentRootId.Value)
                : null;
            return ToDto(note, last is not null && last.UserId != currentUserId);
        }).ToList();
    }

    public async Task<CoachNoteDto?> GetByIdAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var note = await db.CoachNotes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, ct);
        return note is null ? null : ToDto(note, false);
    }

    public async Task<CoachNoteDto> CreateAsync(Guid userId, Guid creatorId, SaveCoachNoteRequest request, CancellationToken ct)
    {
        var rootComment = new Comment
        {
            Id = Guid.NewGuid(),
            UserId = creatorId,
            Body = request.Message,
            Type = CommentType.AddCoachNote,
            Date = DateTime.UtcNow
        };
        rootComment.RootId = rootComment.Id;

        var note = new CoachNote
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CreatorId = creatorId,
            Start = request.Start,
            End = request.End,
            Type = (CoachNoteType)request.NoteType,
            Message = request.Message,
            CommentRootId = rootComment.Id,
            CreatedAt = DateTime.UtcNow
        };

        db.Comments.Add(rootComment);
        db.CoachNotes.Add(note);
        await db.SaveChangesAsync(ct);
        return ToDto(note, false);
    }

    public async Task<CoachNoteDto?> UpdateAsync(Guid userId, Guid id, SaveCoachNoteRequest request, CancellationToken ct)
    {
        var note = await db.CoachNotes.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, ct);
        if (note is null) return null;

        note.Start = request.Start;
        note.End = request.End;
        note.Type = (CoachNoteType)request.NoteType;
        note.Message = request.Message;
        note.UpdatedAt = DateTime.UtcNow;

        if (note.CommentRootId.HasValue)
        {
            var root = await db.Comments.FirstOrDefaultAsync(x => x.Id == note.CommentRootId.Value, ct);
            if (root is not null) root.Body = request.Message;
        }

        await db.SaveChangesAsync(ct);
        return ToDto(note, false);
    }

    public async Task<bool> DeleteAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var note = await db.CoachNotes.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, ct);
        if (note is null) return false;
        db.CoachNotes.Remove(note);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public static string GetTypeName(CoachNoteType type) => type switch
    {
        CoachNoteType.Message => "Message",
        CoachNoteType.Meeting => "Meeting",
        CoachNoteType.Trip => "Trip",
        CoachNoteType.Illness => "Illness",
        CoachNoteType.Attention => "Attention",
        CoachNoteType.Target => "Target",
        CoachNoteType.Pharma => "Pharma",
        CoachNoteType.WomanCycle => "WomanCycle",
        CoachNoteType.TrainingCamp => "TrainingCamp",
        CoachNoteType.ControlWorkout => "ControlWorkout",
        _ => "Other"
    };

    private static CoachNoteDto ToDto(CoachNote note, bool needsAttention) => new()
    {
        Id = note.Id,
        UserId = note.UserId,
        CreatorId = note.CreatorId,
        Start = note.Start,
        End = note.End,
        NoteType = (int)note.Type,
        TypeName = GetTypeName(note.Type),
        Message = note.Message,
        NeedsAttention = needsAttention,
        CreatedAt = note.CreatedAt
    };
}
