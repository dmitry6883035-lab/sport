using SportInMe.ApiContracts.Coach;
using SportInMe.ApiContracts.Workouts;

namespace SportInMe.ApiContracts.Training;

public sealed class TrainingCalendarDto
{
    public DateOnly SelectedDate { get; set; }
    public DateOnly PreviousDate { get; set; }
    public DateOnly NextDate { get; set; }
    public int WeeksCount { get; set; }
    public UserSummaryDto? SubjectUser { get; set; }
    public List<TrainingCalendarWeekDto> Weeks { get; set; } = [];
}

public sealed class TrainingCalendarWeekDto
{
    public DateOnly Start { get; set; }
    public DateOnly End { get; set; }
    public int TotalPlannedSeconds { get; set; }
    public int TotalFactSeconds { get; set; }
    public List<TrainingCalendarDayDto> Days { get; set; } = [];
    public List<TrainingCalendarMesocycleDto> Mesocycles { get; set; } = [];
    public List<TrainingCalendarActivityValueDto> ActivityValues { get; set; } = [];
}

public sealed class TrainingCalendarDayDto
{
    public DateOnly Date { get; set; }
    public bool IsToday { get; set; }
    public List<TrainingCalendarSlotDto> Slots { get; set; } = [];
    public List<TrainingCalendarCoachNoteDto> CoachNotes { get; set; } = [];
    public List<TrainingCalendarMetricValueDto> MetricValues { get; set; } = [];
    public List<TrainingCalendarCompetitionDto> Competitions { get; set; } = [];
}

public sealed class TrainingCalendarSlotDto
{
    public int DayTime { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<WorkoutSessionDto> Workouts { get; set; } = [];
}

public sealed class TrainingCalendarMesocycleDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Color { get; set; } = string.Empty;
    public DateOnly Start { get; set; }
    public DateOnly End { get; set; }
}

public sealed class TrainingCalendarActivityValueDto
{
    public int ActivityId { get; set; }
    public string ActivityName { get; set; } = string.Empty;
    public string? ActivityIconUrl { get; set; }
    public long ValuePlan { get; set; }
    public long ValueFact { get; set; }
    public int DurationPlanSeconds { get; set; }
    public int DurationFactSeconds { get; set; }
}

public sealed class TrainingCalendarCoachNoteDto
{
    public Guid Id { get; set; }
    public int NoteType { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public string? Message { get; set; }
    public bool NeedsAttention { get; set; }
}

public sealed class TrainingCalendarMetricValueDto
{
    public string Id { get; set; } = string.Empty;
    public int DayTime { get; set; }
    public string MetricName { get; set; } = string.Empty;
    public string MetricShortName { get; set; } = string.Empty;
    public decimal Value { get; set; }
}

public sealed class TrainingCalendarCompetitionDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? PictureUrl { get; set; }
}
