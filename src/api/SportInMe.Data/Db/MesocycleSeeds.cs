using SportInMe.Core.Entities;

namespace SportInMe.Data.Db;

internal static class MesocycleSeeds
{
    public static readonly MesocycleNotation[] Notations =
    [
        new() { Id = 1, Name = "Notation1" },
        new() { Id = 2, Name = "Notation2" }
    ];

    public static readonly MesocycleType[] Types =
    [
        new() { Id = 1, MesocycleNotationId = 1, Name = "Mesocycle1", DisplayName = "Установочный", Description = "Mesocycle1Description", Color = "#6f42c1" },
        new() { Id = 2, MesocycleNotationId = 1, Name = "Mesocycle2", DisplayName = "Подготовительный", Description = "Mesocycle2Description", Color = "#2f95dc" },
        new() { Id = 3, MesocycleNotationId = 1, Name = "Mesocycle3", DisplayName = "Силовой", Description = "Mesocycle3Description", Color = "#795548" },
        new() { Id = 4, MesocycleNotationId = 1, Name = "Mesocycle4", DisplayName = "Аэробный", Description = "Mesocycle4Description", Color = "#4caf50" },
        new() { Id = 5, MesocycleNotationId = 1, Name = "Mesocycle5", DisplayName = "Темповой (ПАНО)", Description = "Mesocycle5Description", Color = "#ff9800" },
        new() { Id = 6, MesocycleNotationId = 1, Name = "Mesocycle6", DisplayName = "Интенсивный", Description = "Mesocycle6Description", Color = "#f44336" },
        new() { Id = 7, MesocycleNotationId = 1, Name = "Mesocycle7", DisplayName = "Специальный", Description = "Mesocycle7Description", Color = "#009688" },
        new() { Id = 8, MesocycleNotationId = 1, Name = "Mesocycle8", DisplayName = "Выводящий", Description = "Mesocycle8Description", Color = "#3f51b5" },
        new() { Id = 9, MesocycleNotationId = 1, Name = "Mesocycle9", DisplayName = "Восстановительный", Description = "Mesocycle9Description", Color = "#8bc34a" },
        new() { Id = 10, MesocycleNotationId = 1, Name = "Mesocycle10", DisplayName = "Разгрузочный", Description = "Mesocycle10Description", Color = "#9e9e9e" },
        new() { Id = 11, MesocycleNotationId = 2, Name = "Mesocycle2_1", DisplayName = "Переходный", Description = "Mesocycle2_1Description", Color = "#607d8b" },
        new() { Id = 12, MesocycleNotationId = 2, Name = "Mesocycle2_2", DisplayName = "Подготовительный", Description = "Mesocycle2_2Description", Color = "#2f95dc" },
        new() { Id = 13, MesocycleNotationId = 2, Name = "Mesocycle2_3", DisplayName = "Базовый", Description = "Mesocycle2_3Description", Color = "#4caf50" },
        new() { Id = 14, MesocycleNotationId = 2, Name = "Mesocycle2_4", DisplayName = "Строительство", Description = "Mesocycle2_4Description", Color = "#ff9800" },
        new() { Id = 15, MesocycleNotationId = 2, Name = "Mesocycle2_5", DisplayName = "Пиковый", Description = "Mesocycle2_5Description", Color = "#f44336" },
        new() { Id = 16, MesocycleNotationId = 2, Name = "Mesocycle2_6", DisplayName = "Гоночный", Description = "Mesocycle2_6Description", Color = "#e91e63" }
    ];
}
