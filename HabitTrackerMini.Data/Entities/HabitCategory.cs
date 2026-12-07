namespace HabitTrackerMini.Data.Entities
{
    public class HabitCategory
    {
        public const int NameMaxLength = 60;

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Habit> Habits { get; } = new List<Habit>();
    }
}
