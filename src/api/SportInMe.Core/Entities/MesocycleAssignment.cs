namespace SportInMe.Core.Entities;

public sealed class MesocycleAssignment
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int MesocycleTypeId { get; set; }
    public DateOnly StartDate { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public MesocycleType MesocycleType { get; set; } = null!;
}
