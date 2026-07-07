namespace SportInMe.Core.Entities;

public sealed class MesocycleNotation
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<MesocycleType> Types { get; set; } = new List<MesocycleType>();
}
