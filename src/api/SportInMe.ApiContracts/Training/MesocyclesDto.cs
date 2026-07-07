namespace SportInMe.ApiContracts.Training;

public sealed class MesocyclesDto
{
    public DateOnly Start { get; set; }
    public DateOnly End { get; set; }
    public List<MesocycleNotationDto> Notations { get; set; } = [];
    public List<MesocycleWeekDto> Weeks { get; set; } = [];
}

public sealed class MesocycleNotationDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<MesocycleTypeDto> Types { get; set; } = [];
}

public sealed class MesocycleTypeDto
{
    public int Id { get; set; }
    public int NotationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Color { get; set; } = string.Empty;
}

public sealed class MesocycleWeekDto
{
    public int WeekNo { get; set; }
    public DateOnly Start { get; set; }
    public DateOnly End { get; set; }
    public int TotalPlannedSeconds { get; set; }
    public int TotalFactSeconds { get; set; }
    public List<TrainingCalendarMesocycleDto> Mesocycles { get; set; } = [];
    public List<TrainingCalendarActivityValueDto> ActivityValues { get; set; } = [];
    public List<TrainingCalendarCoachNoteDto> CoachNotes { get; set; } = [];
    public List<TrainingCalendarCompetitionDto> Competitions { get; set; } = [];
}

public sealed class SetMesocycleRequest
{
    public DateOnly Start { get; set; }
    public int MesocycleTypeId { get; set; }
}
