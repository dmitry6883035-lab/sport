using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Xml.Linq;
using SportInMe.ApiContracts.Training;
using SportInMe.Core.Entities;
using SportInMe.Data.Db;

namespace SportInMe.Logic.Training;

public sealed class DeviceDataService(AppDbContext db)
{
    private const int DefaultPageSize = 20;

    public async Task<DeviceDataListDto> GetListAsync(Guid userId, int page, int? pageSize, CancellationToken ct)
    {
        var size = Math.Clamp(pageSize ?? DefaultPageSize, 1, 100);
        var currentPage = Math.Max(page, 1);
        var query = db.DeviceData
            .AsNoTracking()
            .Include(x => x.Activity)
            .Where(x => x.UserId == userId && x.Status != DeviceDataParseStatus.Delete)
            .OrderByDescending(x => x.LoadTime ?? DateTime.MinValue);

        var total = await query.CountAsync(ct);
        var items = await query.Skip((currentPage - 1) * size).Take(size).ToListAsync(ct);

        return new DeviceDataListDto
        {
            Page = currentPage,
            PageSize = size,
            Total = total,
            Items = items.Select(ToListItem).ToList()
        };
    }

    public async Task<DeviceDataDetailsDto?> GetDetailsAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var item = await db.DeviceData
            .AsNoTracking()
            .Include(x => x.Activity)
            .Include(x => x.Laps).ThenInclude(x => x.Trackpoints)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId && x.Status != DeviceDataParseStatus.Delete, ct);

        return item is null ? null : ToDetails(item);
    }

    public async Task<DeviceDataDetailsDto> CreateFromUploadAsync(
        Guid userId,
        string fileName,
        string contentType,
        long length,
        byte[] body,
        CancellationToken ct)
    {
        var extension = Path.GetExtension(fileName).TrimStart('.').ToLowerInvariant();
        var storedFile = new StoredFile
        {
            Id = Guid.NewGuid(),
            StorageKey = Guid.NewGuid().ToString("N"),
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            MimeType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType,
            Name = fileName,
            Extension = extension,
            ContentLength = length,
            FileType = StoredFileType.DeviceData,
            Body = body
        };

        var deviceData = new DeviceData
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            StoredFileId = storedFile.Id,
            FileName = fileName,
            LoadTime = DateTime.UtcNow,
            Status = DeviceDataParseStatus.New
        };
        ParseDeviceData(deviceData, extension, body);

        db.StoredFiles.Add(storedFile);
        db.DeviceData.Add(deviceData);
        await db.SaveChangesAsync(ct);
        return ToDetails(deviceData);
    }

    public async Task<bool> SetStatusAsync(Guid userId, Guid id, DeviceDataParseStatus status, CancellationToken ct)
    {
        var item = await db.DeviceData.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, ct);
        if (item is null) return false;
        item.Status = status;
        await db.SaveChangesAsync(ct);
        return true;
    }

    private static DeviceDataListItemDto ToListItem(DeviceData item) => new()
    {
        Id = item.Id,
        FileName = item.FileName,
        ActivityId = item.ActivityId,
        ActivityName = item.Activity?.Name,
        WorkoutSessionId = item.WorkoutSessionId,
        LoadTime = item.LoadTime,
        Start = item.Start,
        DurationSeconds = item.DurationSeconds,
        DistanceMeters = item.DistanceMeters,
        Status = (int)item.Status
    };

    private static DeviceDataDetailsDto ToDetails(DeviceData item)
    {
        var dto = new DeviceDataDetailsDto
        {
            Id = item.Id,
            FileName = item.FileName,
            ActivityId = item.ActivityId,
            ActivityName = item.Activity?.Name,
            WorkoutSessionId = item.WorkoutSessionId,
            LoadTime = item.LoadTime,
            Start = item.Start,
            DurationSeconds = item.DurationSeconds,
            DistanceMeters = item.DistanceMeters,
            Status = (int)item.Status,
            Note = item.Note,
            ActivitySport = item.ActivitySport
        };

        dto.Laps = item.Laps
            .OrderBy(x => x.StartTime)
            .Select(lap => new DeviceDataLapDto
            {
                Id = lap.Id,
                StartTime = lap.StartTime,
                TotalTimeSeconds = lap.TotalTimeSeconds,
                DistanceMeters = lap.DistanceMeters,
                MaximumSpeed = lap.MaximumSpeed,
                Calories = lap.Calories,
                AverageHeartRateBpm = lap.AverageHeartRateBpm,
                MaximumHeartRateBpm = lap.MaximumHeartRateBpm,
                Trackpoints = lap.Trackpoints
                    .OrderBy(x => x.Time)
                    .Select(point => new DeviceDataTrackPointDto
                    {
                        Time = point.Time,
                        LatitudeDegrees = point.LatitudeDegrees,
                        LongitudeDegrees = point.LongitudeDegrees,
                        AltitudeMeters = point.AltitudeMeters,
                        DistanceMeters = point.DistanceMeters,
                        HeartRateBpm = point.HeartRateBpm,
                        Cadence = point.Cadence,
                        Power = point.Power,
                        Speed = point.Speed
                    })
                    .ToList()
            })
            .ToList();

        return dto;
    }

    private static void ParseDeviceData(DeviceData deviceData, string extension, byte[] body)
    {
        switch (extension)
        {
            case "tcx":
                ParseTcx(deviceData, body);
                break;
            case "hrm":
                ParseHrm(deviceData, body);
                break;
            case "fit":
                deviceData.Status = DeviceDataParseStatus.Attention;
                deviceData.Note = "FIT binary parser source is present in the old .NET Framework project and must be ported before parsing this file.";
                break;
            default:
                deviceData.Status = DeviceDataParseStatus.Attention;
                deviceData.Note = $"Unsupported device-data extension: {extension}.";
                break;
        }
    }

    private static void ParseTcx(DeviceData deviceData, byte[] body)
    {
        using var stream = new MemoryStream(body);
        var doc = XDocument.Load(stream);
        var activities = doc.Descendants().Where(x => x.Name.LocalName == "Activity").ToList();
        var firstActivity = activities.FirstOrDefault();
        deviceData.ActivitySport = firstActivity?.Attribute("Sport")?.Value;
        deviceData.Start = ParseDate(firstActivity?.Descendants().FirstOrDefault(x => x.Name.LocalName == "Id")?.Value);

        foreach (var lapElement in doc.Descendants().Where(x => x.Name.LocalName == "Lap"))
        {
            var lap = new DeviceDataLap
            {
                Id = Guid.NewGuid(),
                DeviceDataId = deviceData.Id,
                StartTime = ParseDate(lapElement.Attribute("StartTime")?.Value),
                TotalTimeSeconds = ParseDecimal(lapElement.Elements().FirstOrDefault(x => x.Name.LocalName == "TotalTimeSeconds")?.Value),
                DistanceMeters = ParseDecimal(lapElement.Elements().FirstOrDefault(x => x.Name.LocalName == "DistanceMeters")?.Value),
                MaximumSpeed = ParseDecimal(lapElement.Elements().FirstOrDefault(x => x.Name.LocalName == "MaximumSpeed")?.Value),
                Calories = ParseDecimal(lapElement.Elements().FirstOrDefault(x => x.Name.LocalName == "Calories")?.Value),
                AverageHeartRateBpm = ParseInt(lapElement.Descendants().FirstOrDefault(x => x.Name.LocalName == "AverageHeartRateBpm")?.Elements().FirstOrDefault(x => x.Name.LocalName == "Value")?.Value),
                MaximumHeartRateBpm = ParseInt(lapElement.Descendants().FirstOrDefault(x => x.Name.LocalName == "MaximumHeartRateBpm")?.Elements().FirstOrDefault(x => x.Name.LocalName == "Value")?.Value)
            };

            foreach (var pointElement in lapElement.Descendants().Where(x => x.Name.LocalName == "Trackpoint"))
            {
                lap.Trackpoints.Add(new DeviceDataTrackPoint
                {
                    Id = Guid.NewGuid(),
                    DeviceDataLapId = lap.Id,
                    Time = ParseDate(pointElement.Elements().FirstOrDefault(x => x.Name.LocalName == "Time")?.Value),
                    LatitudeDegrees = ParseDecimal(pointElement.Descendants().FirstOrDefault(x => x.Name.LocalName == "LatitudeDegrees")?.Value),
                    LongitudeDegrees = ParseDecimal(pointElement.Descendants().FirstOrDefault(x => x.Name.LocalName == "LongitudeDegrees")?.Value),
                    AltitudeMeters = ParseDecimal(pointElement.Elements().FirstOrDefault(x => x.Name.LocalName == "AltitudeMeters")?.Value),
                    DistanceMeters = ParseDecimal(pointElement.Elements().FirstOrDefault(x => x.Name.LocalName == "DistanceMeters")?.Value),
                    HeartRateBpm = ParseInt(pointElement.Descendants().FirstOrDefault(x => x.Name.LocalName == "HeartRateBpm")?.Elements().FirstOrDefault(x => x.Name.LocalName == "Value")?.Value),
                    Cadence = ParseDecimal(pointElement.Elements().FirstOrDefault(x => x.Name.LocalName == "Cadence")?.Value),
                    Speed = ParseDecimal(pointElement.Descendants().FirstOrDefault(x => x.Name.LocalName is "Speed" or "speed")?.Value),
                    Power = ParseDecimal(pointElement.Descendants().FirstOrDefault(x => x.Name.LocalName is "Watts" or "watts")?.Value)
                });
            }

            deviceData.Laps.Add(lap);
        }

        deviceData.DurationSeconds = deviceData.Laps.Sum(x => x.TotalTimeSeconds ?? 0);
        deviceData.DistanceMeters = deviceData.Laps.Sum(x => x.DistanceMeters ?? 0);
        deviceData.Status = DeviceDataParseStatus.Ready;
    }

    private static void ParseHrm(DeviceData deviceData, byte[] body)
    {
        var text = System.Text.Encoding.UTF8.GetString(body);
        var lines = text.Replace("\r\n", "\n").Split('\n');
        var date = ReadHrmValue(lines, "Date");
        var startTime = ReadHrmValue(lines, "StartTime");
        var interval = ParseInt(ReadHrmValue(lines, "Interval")) ?? 1;
        var start = DateTime.TryParseExact($"{date} {startTime}", ["yyyyMMdd HH:mm:ss.0", "yyyyMMdd HH:mm:ss"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedStart)
            ? parsedStart
            : DateTime.UtcNow;
        var dataStart = Array.FindIndex(lines, line => line.Trim() == "[HRData]");
        var lap = new DeviceDataLap
        {
            Id = Guid.NewGuid(),
            DeviceDataId = deviceData.Id,
            StartTime = start
        };

        if (dataStart >= 0)
        {
            var index = 0;
            foreach (var line in lines.Skip(dataStart + 1).Where(line => !string.IsNullOrWhiteSpace(line) && !line.StartsWith('[')))
            {
                var parts = line.Split('\t', ' ', StringSplitOptions.RemoveEmptyEntries);
                lap.Trackpoints.Add(new DeviceDataTrackPoint
                {
                    Id = Guid.NewGuid(),
                    DeviceDataLapId = lap.Id,
                    Time = start.AddSeconds(index * interval),
                    HeartRateBpm = parts.Length > 0 ? ParseInt(parts[0]) : null,
                    Speed = parts.Length > 1 ? ParseDecimal(parts[1]) : null,
                    Cadence = parts.Length > 2 ? ParseDecimal(parts[2]) : null,
                    AltitudeMeters = parts.Length > 3 ? ParseDecimal(parts[3]) : null,
                    Power = parts.Length > 4 ? ParseDecimal(parts[4]) : null
                });
                index++;
            }
        }

        lap.TotalTimeSeconds = lap.Trackpoints.Count * interval;
        deviceData.Start = start;
        deviceData.DurationSeconds = lap.TotalTimeSeconds;
        deviceData.ActivitySport = "HRM";
        deviceData.Laps.Add(lap);
        deviceData.Status = DeviceDataParseStatus.Ready;
    }

    private static string? ReadHrmValue(string[] lines, string key)
    {
        var prefix = $"{key}=";
        return lines.FirstOrDefault(line => line.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))?[prefix.Length..].Trim();
    }

    private static DateTime? ParseDate(string? value) =>
        DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result) ? result : null;

    private static decimal? ParseDecimal(string? value) =>
        decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) ? result : null;

    private static int? ParseInt(string? value) =>
        int.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) ? result : null;
}
