using SportInMe.Core.Entities;

namespace SportInMe.Data.Db;

internal static class ActivitySeeds
{
    public static readonly Activity[] All =
    [
        new() { Id = 1, Name = "Run", Description = "Running", IconUrl = "/activities/Run.png" },
        new() { Id = 2, Name = "Bike", Description = "Cycling", IconUrl = "/activities/Bike.png" },
        new() { Id = 3, Name = "Swim", Description = "Swimming", IconUrl = "/activities/Swim.png" },
        new() { Id = 4, Name = "Gym", Description = "Gym training", IconUrl = "/activities/Gym.png" },
        new() { Id = 5, Name = "Yoga", Description = "Yoga", IconUrl = "/activities/Yoga.png" },
        new() { Id = 6, Name = "NordicWalking", Description = "Nordic walking", IconUrl = "/activities/NordicWalking.png" },
        new() { Id = 7, Name = "Pilates", Description = "Pilates", IconUrl = "/activities/Pilates.png" },
        new() { Id = 8, Name = "Rest", Description = "Rest day", IconUrl = "/activities/Rest.png" },
        new() { Id = 9, Name = "Ski", Description = "Skiing", IconUrl = "/activities/Ski.png" },
        new() { Id = 10, Name = "Skiing", Description = "Cross-country skiing", IconUrl = "/activities/Skiing.png" },
        new() { Id = 11, Name = "Equestrian", Description = "Horse riding", IconUrl = "/activities/Equestrian.png" },
        new() { Id = 12, Name = "GameSport", Description = "Team sports", IconUrl = "/activities/GameSport.png" },
        new() { Id = 13, Name = "Physiotherapy", Description = "Physiotherapy", IconUrl = "/activities/Physiotherapy.png" },
        new() { Id = 14, Name = "Stratching", Description = "Stretching", IconUrl = "/activities/Stratching.png" },
        new() { Id = 15, Name = "Boxing", Description = "Boxing", IconUrl = "/activities/Boxing.png" },
    ];
}
