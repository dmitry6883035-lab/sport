using SportInMe.Core.Entities;

namespace SportInMe.Data.Db;

internal static class TrainingCoreSeeds
{
    public static readonly Metric[] Metrics =
    [
        new() { Id = 1, Name = "Weight", ShortName = "kg", Note = "Body weight" },
        new() { Id = 2, Name = "RestingPulse", ShortName = "bpm", Note = "Resting heart rate" },
        new() { Id = 3, Name = "SleepHours", ShortName = "h", Note = "Sleep duration" },
        new() { Id = 4, Name = "Wellbeing", ShortName = "pts", Note = "Subjective wellbeing" }
    ];

    public static readonly ZoneType[] ZoneTypes =
    [
        new() { Id = 1, Name = "RunHeartRate", ActivityId = 1, Note = "Running heart-rate zones", Parameter = 1 },
        new() { Id = 2, Name = "BikeHeartRate", ActivityId = 2, Note = "Cycling heart-rate zones", Parameter = 1 },
        new() { Id = 3, Name = "SwimHeartRate", ActivityId = 3, Note = "Swimming heart-rate zones", Parameter = 1 }
    ];

    public static readonly Zone[] Zones =
    [
        new() { Id = 1, ZoneTypeId = 1, Name = "Zone1", Note = "Very easy" },
        new() { Id = 2, ZoneTypeId = 1, Name = "Zone2", Note = "Easy" },
        new() { Id = 3, ZoneTypeId = 1, Name = "Zone3", Note = "Moderate" },
        new() { Id = 4, ZoneTypeId = 1, Name = "Zone4", Note = "Hard" },
        new() { Id = 5, ZoneTypeId = 1, Name = "Zone5", Note = "Maximum" },
        new() { Id = 6, ZoneTypeId = 2, Name = "Zone1", Note = "Very easy" },
        new() { Id = 7, ZoneTypeId = 2, Name = "Zone2", Note = "Easy" },
        new() { Id = 8, ZoneTypeId = 2, Name = "Zone3", Note = "Moderate" },
        new() { Id = 9, ZoneTypeId = 2, Name = "Zone4", Note = "Hard" },
        new() { Id = 10, ZoneTypeId = 2, Name = "Zone5", Note = "Maximum" },
        new() { Id = 11, ZoneTypeId = 3, Name = "Zone1", Note = "Very easy" },
        new() { Id = 12, ZoneTypeId = 3, Name = "Zone2", Note = "Easy" },
        new() { Id = 13, ZoneTypeId = 3, Name = "Zone3", Note = "Moderate" },
        new() { Id = 14, ZoneTypeId = 3, Name = "Zone4", Note = "Hard" },
        new() { Id = 15, ZoneTypeId = 3, Name = "Zone5", Note = "Maximum" }
    ];

    public static readonly ActivityPlace[] ActivityPlaces =
    [
        new() { Id = 1, ActivityId = 1, Name = "Street", SortOrder = 1 },
        new() { Id = 2, ActivityId = 1, Name = "Track", SortOrder = 2 },
        new() { Id = 3, ActivityId = 2, Name = "Road", SortOrder = 1 },
        new() { Id = 4, ActivityId = 2, Name = "Trainer", SortOrder = 2 },
        new() { Id = 5, ActivityId = 3, Name = "Pool", SortOrder = 1 },
        new() { Id = 6, ActivityId = 4, Name = "Gym", SortOrder = 1 }
    ];
}
