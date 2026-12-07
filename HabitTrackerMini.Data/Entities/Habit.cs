namespace HabitTrackerMini.Data.Entities
{
    public class Habit
    {
        public const int NameMaxLength = 100;
        public const int DescriptionMaxLength = 500;
        public const int MinWeeklyGoal = 1;
        public const int MaxWeeklyGoal = 7;

        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        public HabitCategory Category { get; set; } = null!;

        public int WeeklyGoal { get; set; }

        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<HabitEntry> Entries { get; } = new List<HabitEntry>();
    }
}
