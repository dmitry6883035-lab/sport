using Microsoft.EntityFrameworkCore;
using SportInMe.ApiContracts.Activities;
using SportInMe.Data.Db;

namespace SportInMe.Logic.Activities;

public sealed class ActivityService(AppDbContext db)
{
    public async Task<List<ActivityDto>> GetAllAsync(CancellationToken ct) =>
        await db.Activities
            .OrderBy(a => a.Name)
            .Select(a => new ActivityDto
            {
                Id = a.Id,
                Name = a.Name,
                Description = a.Description,
                IconUrl = a.IconUrl
            })
            .ToListAsync(ct);

    public async Task<List<ActivityPlaceDto>> GetPlacesAsync(int? activityId, CancellationToken ct)
    {
        var query = db.ActivityPlaces.AsNoTracking();
        if (activityId.HasValue) query = query.Where(x => x.ActivityId == activityId.Value);

        return await query
            .OrderBy(x => x.ActivityId)
            .ThenBy(x => x.SortOrder)
            .ThenBy(x => x.Name)
            .Select(x => new ActivityPlaceDto
            {
                Id = x.Id,
                ActivityId = x.ActivityId,
                Name = x.Name
            })
            .ToListAsync(ct);
    }
}
