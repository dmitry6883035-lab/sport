namespace SportInMe.ApiContracts.Coach;

public sealed class SportsmenListDto
{
    public string WeekStart { get; set; } = string.Empty;
    public UserSummaryDto? SelectedTrainer { get; set; }
    public SportsmanDto[] Sportsmen { get; set; } = [];
}
