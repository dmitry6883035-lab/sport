using Microsoft.EntityFrameworkCore;
using SportInMe.ApiContracts.Training;
using SportInMe.Core.Entities;
using SportInMe.Data.Db;

namespace SportInMe.Logic.Training;

public sealed class ZonesService(AppDbContext db)
{
    public async Task<UserZonesDto> GetUserZonesAsync(Guid userId, int? zoneTypeId, CancellationToken ct)
    {
        var zoneTypes = await db.ZoneTypes
            .AsNoTracking()
            .Include(x => x.Activity)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

        var selectedTypeId = zoneTypeId ?? zoneTypes.FirstOrDefault()?.Id ?? 0;

        var zones = await db.Zones
            .AsNoTracking()
            .Where(x => x.ZoneTypeId == selectedTypeId)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

        var zoneIds = zones.Select(x => x.Id).ToArray();
        var userZones = await db.UserZones
            .AsNoTracking()
            .Where(x => x.UserId == userId && zoneIds.Contains(x.ZoneId))
            .ToListAsync(ct);

        return new UserZonesDto
        {
            ZoneTypeId = selectedTypeId,
            ZoneTypes = zoneTypes.Select(ToDto).ToList(),
            Zones = zones.Select(zone =>
            {
                var userZone = userZones.FirstOrDefault(x => x.ZoneId == zone.Id);
                return new UserZoneDto
                {
                    ZoneId = zone.Id,
                    Name = zone.Name,
                    Note = zone.Note,
                    ValueMin = userZone?.ValueMin,
                    ValueMax = userZone?.ValueMax
                };
            }).ToList()
        };
    }

    public async Task SaveUserZonesAsync(Guid userId, SaveUserZonesRequest request, CancellationToken ct)
    {
        var zones = await db.Zones
            .Where(x => x.ZoneTypeId == request.ZoneTypeId)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

        var zoneIds = zones.Select(x => x.Id).ToArray();
        var existing = await db.UserZones
            .Where(x => x.UserId == userId && zoneIds.Contains(x.ZoneId))
            .ToListAsync(ct);

        decimal? previousMax = null;
        foreach (var zone in zones)
        {
            var requestZone = request.Zones.FirstOrDefault(x => x.ZoneId == zone.Id);
            var current = existing.FirstOrDefault(x => x.ZoneId == zone.Id);
            if (requestZone?.ValueMax is null)
            {
                if (current is not null) db.UserZones.Remove(current);
                continue;
            }

            if (current is null)
            {
                db.UserZones.Add(new UserZone
                {
                    UserId = userId,
                    ZoneId = zone.Id,
                    ValueMin = previousMax,
                    ValueMax = requestZone.ValueMax
                });
            }
            else
            {
                current.ValueMin = previousMax;
                current.ValueMax = requestZone.ValueMax;
            }

            previousMax = requestZone.ValueMax;
        }

        await db.SaveChangesAsync(ct);
    }

    private static ZoneTypeDto ToDto(ZoneType zoneType) => new()
    {
        Id = zoneType.Id,
        Name = zoneType.Name,
        ActivityId = zoneType.ActivityId,
        ActivityName = zoneType.Activity.Name,
        Note = zoneType.Note
    };
}
