namespace SportInMe.Logic.Workouts;

internal static class WorkoutDurationHelper
{
    public static int ParseToSeconds(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return 0;
        var parts = value.Split(':');
        if (parts.Length != 3) return 0;
        if (!int.TryParse(parts[0], out var h)) return 0;
        if (!int.TryParse(parts[1], out var m)) return 0;
        if (!int.TryParse(parts[2], out var s)) return 0;
        return h * 3600 + m * 60 + s;
    }

    public static string FormatFromSeconds(int seconds)
    {
        if (seconds < 0) seconds = 0;
        var h = seconds / 3600;
        var m = seconds % 3600 / 60;
        var s = seconds % 60;
        return $"{h:D2}:{m:D2}:{s:D2}";
    }
}
