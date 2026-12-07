using HabitTrackerMini.Services.DTOs.Habits;
using HabitTrackerMini.Services.Models;

namespace HabitTrackerMini.Services.Contracts;

public interface IHabitService
{
    Task<IReadOnlyList<HabitListDto>> GetAllAsync(CancellationToken cancellationToken);

    Task CreateAsync(HabitCreateDto dto, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(string name, string category, int? exceptId, CancellationToken cancellationToken);
    Task<HabitEditDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id, HabitEditDto dto, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);

    Task<HabitDetails?> GetDetailsAsync(int id, CancellationToken cancellationToken);

    Task<HabitCompletionResult> CompleteTodayAsync(int id, CancellationToken cancellationToken);
}
