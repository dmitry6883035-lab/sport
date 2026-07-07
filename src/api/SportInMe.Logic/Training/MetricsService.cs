using Microsoft.EntityFrameworkCore;
using SportInMe.ApiContracts.Training;
using SportInMe.Core.Entities;
using SportInMe.Data.Db;

namespace SportInMe.Logic.Training;

public sealed class MetricsService(AppDbContext db)
{
    public async Task<UserMetricsDto> GetUserMetricsAsync(Guid userId, CancellationToken ct)
    {
        var selected = await db.UserMetrics
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Select(x => x.MetricId)
            .ToListAsync(ct);

        var metrics = await db.Metrics.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);
        return new UserMetricsDto
        {
            Metrics = metrics.Select(m => new UserMetricDto
            {
                Id = m.Id,
                Name = m.Name,
                ShortName = m.ShortName,
                Note = m.Note,
                IsSelected = selected.Contains(m.Id)
            }).ToList()
        };
    }

    public async Task SaveUserMetricsAsync(Guid userId, SaveUserMetricsRequest request, CancellationToken ct)
    {
        var existing = await db.UserMetrics.Where(x => x.UserId == userId).ToListAsync(ct);
        db.UserMetrics.RemoveRange(existing);

        var metricIds = await db.Metrics
            .Where(x => request.MetricIds.Contains(x.Id))
            .Select(x => x.Id)
            .ToListAsync(ct);

        db.UserMetrics.AddRange(metricIds.Distinct().Select(id => new UserMetric
        {
            UserId = userId,
            MetricId = id
        }));

        await db.SaveChangesAsync(ct);
    }

    public async Task<MetricValuesDto> GetValuesAsync(Guid userId, DateOnly date, WorkoutDayTime dayTime, CancellationToken ct)
    {
        var userMetrics = await db.UserMetrics
            .AsNoTracking()
            .Include(x => x.Metric)
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.MetricId)
            .ToListAsync(ct);

        if (userMetrics.Count == 0)
        {
            var metrics = await db.Metrics.AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);
            userMetrics = metrics.Select(m => new UserMetric { UserId = userId, MetricId = m.Id, Metric = m }).ToList();
        }

        var current = await db.MetricValues
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.Date == date && x.DayTime == dayTime)
            .ToListAsync(ct);

        var hasCurrent = current.Count > 0;
        var sourceValues = hasCurrent
            ? current
            : await db.MetricValues
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.Date < date && x.DayTime == dayTime)
                .GroupBy(x => x.MetricId)
                .Select(g => g.OrderByDescending(x => x.Date).First())
                .ToListAsync(ct);

        return new MetricValuesDto
        {
            Date = date,
            DayTime = (int)dayTime,
            Values = userMetrics.Select(um =>
            {
                var value = sourceValues.FirstOrDefault(x => x.MetricId == um.MetricId);
                return new MetricValueDto
                {
                    Id = BuildMetricValueId(userId, um.MetricId, date, dayTime),
                    MetricId = um.MetricId,
                    MetricName = um.Metric.Name,
                    MetricShortName = um.Metric.ShortName,
                    Date = date,
                    DayTime = (int)dayTime,
                    Value = value?.Value,
                    IsCopiedFromPrevious = !hasCurrent && value is not null
                };
            }).ToList()
        };
    }

    public async Task SaveValuesAsync(Guid userId, SaveMetricValuesRequest request, CancellationToken ct)
    {
        var dayTime = (WorkoutDayTime)request.DayTime;
        var metricIds = request.Values.Select(x => x.MetricId).Distinct().ToArray();
        var existing = await db.MetricValues
            .Where(x => x.UserId == userId && x.Date == request.Date && x.DayTime == dayTime && metricIds.Contains(x.MetricId))
            .ToListAsync(ct);

        foreach (var item in request.Values)
        {
            var current = existing.FirstOrDefault(x => x.MetricId == item.MetricId);
            if (item.Value is null)
            {
                if (current is not null) db.MetricValues.Remove(current);
                continue;
            }

            if (current is null)
            {
                db.MetricValues.Add(new MetricValue
                {
                    UserId = userId,
                    MetricId = item.MetricId,
                    Date = request.Date,
                    DayTime = dayTime,
                    Value = item.Value.Value
                });
            }
            else
            {
                current.Value = item.Value.Value;
            }
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteValuesAsync(Guid userId, DateOnly date, WorkoutDayTime dayTime, CancellationToken ct)
    {
        var existing = await db.MetricValues
            .Where(x => x.UserId == userId && x.Date == date && x.DayTime == dayTime)
            .ToListAsync(ct);
        db.MetricValues.RemoveRange(existing);
        await db.SaveChangesAsync(ct);
    }

    public static string BuildMetricValueId(Guid userId, int metricId, DateOnly date, WorkoutDayTime dayTime) =>
        $"{userId:N}:{metricId}:{date:yyyyMMdd}:{(int)dayTime}";
}
