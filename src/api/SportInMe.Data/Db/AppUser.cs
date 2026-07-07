using Microsoft.AspNetCore.Identity;
using SportInMe.Core.Entities;

namespace SportInMe.Data.Db;

public sealed class AppUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Athlete;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<WorkoutSession> WorkoutSessions { get; set; } = new List<WorkoutSession>();
}
