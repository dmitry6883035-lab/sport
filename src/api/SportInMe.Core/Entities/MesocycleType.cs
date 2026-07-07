namespace SportInMe.Core.Entities;

public sealed class MesocycleType
{
    public int Id { get; set; }
    public int MesocycleNotationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Color { get; set; } = string.Empty;
    public MesocycleNotation Notation { get; set; } = null!;
    public ICollection<MesocycleAssignment> Assignments { get; set; } = new List<MesocycleAssignment>();
}
