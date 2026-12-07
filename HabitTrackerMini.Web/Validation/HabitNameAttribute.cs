using System.ComponentModel.DataAnnotations;

namespace HabitTrackerMini.Web.Validation;

public class HabitNameAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is string name && !name.Any(char.IsLetterOrDigit))
            return new ValidationResult("Името трябва да съдържа поне една буква или цифра.");

        return ValidationResult.Success;
    }
}