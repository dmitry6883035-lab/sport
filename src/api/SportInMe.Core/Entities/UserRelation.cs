namespace SportInMe.Core.Entities;

public sealed class UserRelation
{
    public Guid UserForWhomId { get; set; }
    public Guid UserWhoId { get; set; }
    public bool IsTrainer { get; set; }
}
