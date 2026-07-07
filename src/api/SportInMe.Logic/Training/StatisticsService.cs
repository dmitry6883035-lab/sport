using System.Text;
using Microsoft.EntityFrameworkCore;
using SportInMe.ApiContracts.Training;
using SportInMe.Core.Entities;
using SportInMe.Data.Db;

namespace SportInMe.Logic.Training;

public sealed class StatisticsService(AppDbContext db)
{
    public async Task<PlannedActualStatisticsDto> GetPlannedActualAsync(Guid userId, DateOnly start, DateOnly end, CancellationToken ct)
    {
        var items = await db.WorkoutActivityItems
            .AsNoTracking()
            .Include(x => x.Activity)
            .Include(x => x.Session)
            .Where(x => x.Session.UserId == userId && x.Session.WorkoutDate >= start && x.Session.WorkoutDate <= end)
            .ToListAsync(ct);

        return new PlannedActualStatisticsDto
        {
            Start = start,
            End = end,
            Activities = items
                .GroupBy(x => new { x.ActivityId, x.Activity.Name })
                .OrderBy(x => x.Key.Name)
                .Select(g => new ActivityPlannedActualDto
                {
                    ActivityId = g.Key.ActivityId,
                    ActivityName = g.Key.Name,
                    ValuePlan = g.Sum(x => x.ValuePlanMeters),
                    ValueFact = g.Sum(x => x.ValueFactMeters),
                    DurationPlanSeconds = g.Sum(x => x.DurationPlanSeconds),
                    DurationFactSeconds = g.Sum(x => x.DurationFactSeconds)
                })
                .ToList()
        };
    }

    public async Task<MetricsStatisticsDto> GetMetricsAsync(Guid userId, DateOnly start, DateOnly end, WorkoutDayTime dayTime, CancellationToken ct)
    {
        var values = await db.MetricValues
            .AsNoTracking()
            .Include(x => x.Metric)
            .Where(x => x.UserId == userId && x.Date >= start && x.Date <= end && x.DayTime == dayTime)
            .OrderBy(x => x.Date)
            .ToListAsync(ct);

        var workouts = await db.WorkoutSessions
            .AsNoTracking()
            .Include(x => x.Activities)
            .Where(x => x.UserId == userId && x.WorkoutDate >= start && x.WorkoutDate <= end)
            .ToListAsync(ct);

        return new MetricsStatisticsDto
        {
            Start = start,
            End = end,
            DayTime = (int)dayTime,
            Metrics = values
                .GroupBy(x => new { x.MetricId, x.Metric.Name, x.Metric.ShortName })
                .OrderBy(x => x.Key.Name)
                .Select(g => new MetricSeriesDto
                {
                    MetricId = g.Key.MetricId,
                    MetricName = g.Key.Name,
                    MetricShortName = g.Key.ShortName,
                    Points = g.Select(x => new MetricSeriesPointDto { Date = x.Date, Value = x.Value }).ToList()
                })
                .ToList(),
            WorkoutDurations = workouts
                .GroupBy(x => x.WorkoutDate)
                .OrderBy(x => x.Key)
                .Select(g => new WorkoutDurationSeriesPointDto
                {
                    Date = g.Key,
                    DurationPlanSeconds = g.Sum(x => x.Activities.Sum(a => a.DurationPlanSeconds)),
                    DurationFactSeconds = g.Sum(x => x.Activities.Sum(a => a.DurationFactSeconds))
                })
                .ToList()
        };
    }

    public static byte[] ToCsv(PlannedActualStatisticsDto stats)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Activity,Plan meters,Fact meters,Plan seconds,Fact seconds");
        foreach (var activity in stats.Activities)
        {
            sb.AppendLine($"{Escape(activity.ActivityName)},{activity.ValuePlan},{activity.ValueFact},{activity.DurationPlanSeconds},{activity.DurationFactSeconds}");
        }
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    public static byte[] ToCsv(MetricsStatisticsDto stats)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Metric,Date,Value");
        foreach (var metric in stats.Metrics)
        {
            foreach (var point in metric.Points)
            {
                sb.AppendLine($"{Escape(metric.MetricName)},{point.Date:yyyy-MM-dd},{point.Value}");
            }
        }
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static string Escape(string value) => value.Contains(',') || value.Contains('"')
        ? $"\"{value.Replace("\"", "\"\"")}\""
        : value;
}
