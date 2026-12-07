namespace HabitTrackerMini.Services.DTOs.Habits;

public class HabitCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int WeeklyGoal { get; set; }
    public string? Description { get; set; }
}