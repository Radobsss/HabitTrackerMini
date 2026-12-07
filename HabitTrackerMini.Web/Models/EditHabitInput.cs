using System.ComponentModel.DataAnnotations;

namespace HabitTrackerMini.Web.Models;

public class EditHabitInput : CreateHabitInput
{
    [Display(Name = "Активен")]
    public bool IsActive { get; set; }
}