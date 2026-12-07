using System.ComponentModel.DataAnnotations;
using HabitTrackerMini.Data.Entities;

namespace HabitTrackerMini.Web.Models
{
    public class CreateHabitInput
    {
        [HabitTrackerMini.Web.Validation.HabitName]
        [Display(Name = "Име")]
        [Required(ErrorMessage = "Въведи име на навика.")]
        [StringLength(Habit.NameMaxLength, ErrorMessage = "Името може да съдържа до {1} знака.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Категория")]
        [Required(ErrorMessage = "Въведи категория.")]
        [StringLength(HabitCategory.NameMaxLength, ErrorMessage = "Категорията може да съдържа до {1} знака.")]
        public string Category { get; set; } = string.Empty;

        [Display(Name = "Дни седмично")]
        [Range(Habit.MinWeeklyGoal, Habit.MaxWeeklyGoal, ErrorMessage = "Седмичната цел трябва да е между {1} и {2} дни.")]
        public int WeeklyGoal { get; set; } = 3;

        [Display(Name = "Описание (по желание)")]
        [StringLength(Habit.DescriptionMaxLength, ErrorMessage = "Описанието може да съдържа до {1} знака.")]
        public string? Description { get; set; }
    }
}
