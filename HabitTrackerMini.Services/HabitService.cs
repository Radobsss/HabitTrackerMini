using HabitTrackerMini.Data;
using HabitTrackerMini.Data.Entities;
using HabitTrackerMini.Services.Contracts;
using HabitTrackerMini.Services.DTOs.Habits;
using HabitTrackerMini.Services.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HabitTrackerMini.Services;

public class HabitService : IHabitService
{
    private readonly HabitDbContext context;
    private readonly TimeProvider clock;

    public HabitService(HabitDbContext context, TimeProvider clock)
    {
        this.context = context;
        this.clock = clock;
    }

    public async Task<IReadOnlyList<HabitListDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Habits.AsNoTracking()
            .OrderByDescending(habit => habit.IsActive)
            .ThenBy(habit => habit.Name)
            .ThenBy(habit => habit.Id)
            .Select(habit => new HabitListDto(habit.Id, habit.Name, habit.Category.Name, habit.WeeklyGoal, habit.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task CreateAsync(HabitCreateDto dto, CancellationToken cancellationToken)
    {
        var categoryName = dto.Category.Trim();
        var existingCategory = await context.HabitCategories
            .SingleOrDefaultAsync(item => item.Name == categoryName, cancellationToken);
        var habitCategory = existingCategory ?? new HabitCategory { Name = categoryName };
        var habit = new Habit
        {
            Name = dto.Name.Trim(),
            Category = habitCategory,
            WeeklyGoal = dto.WeeklyGoal,
            Description = dto.Description?.Trim() ?? string.Empty
        };
        context.Habits.Add(habit);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (existingCategory is null &&
            exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // Another request may have saved this category since the lookup.
            context.Entry(habit).State = EntityState.Detached;
            context.Entry(habitCategory).State = EntityState.Detached;
            habit.Category = await context.HabitCategories
                .SingleAsync(item => item.Name == categoryName, cancellationToken);
            context.Habits.Add(habit);
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    public Task<bool> ExistsAsync(string name, string category, int? exceptId, CancellationToken cancellationToken)
    {
        name = name.Trim();
        category = category.Trim();
        return context.Habits.AnyAsync(h => h.Id != exceptId && h.Name == name && h.Category.Name == category, cancellationToken);
    }

    public Task<HabitEditDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return context.Habits.AsNoTracking().Where(h => h.Id == id)
            .Select(h => new HabitEditDto
            {
                Name = h.Name,
                Category = h.Category.Name,
                WeeklyGoal = h.WeeklyGoal,
                Description = h.Description,
                IsActive = h.IsActive
            }).SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(int id, HabitEditDto dto, CancellationToken cancellationToken)
    {
        var habit = await context.Habits.FindAsync(new object[] { id }, cancellationToken);
        if (habit is null) return false;

        var categoryName = dto.Category.Trim();
        var category = await context.HabitCategories.SingleOrDefaultAsync(c => c.Name == categoryName, cancellationToken);
        habit.Category = category ?? new HabitCategory { Name = categoryName };
        habit.Name = dto.Name.Trim();
        habit.Description = dto.Description?.Trim() ?? string.Empty;
        habit.WeeklyGoal = dto.WeeklyGoal;
        habit.IsActive = dto.IsActive;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var habit = await context.Habits.FindAsync(new object[] { id }, cancellationToken);
        if (habit is null) return false;
        context.Habits.Remove(habit);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<HabitDetails?> GetDetailsAsync(int id, CancellationToken cancellationToken)
    {
        var habit = await context.Habits.AsNoTracking()
            .Include(item => item.Category)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (habit is null)
        {
            return null;
        }

        var dates = await context.HabitEntries.AsNoTracking()
            .Where(entry => entry.HabitId == id)
            .OrderByDescending(entry => entry.Date)
            .Select(entry => entry.Date)
            .ToListAsync(cancellationToken);

        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        var daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
        var weekStart = today.AddDays(-daysSinceMonday);
        var weekEnd = weekStart.AddDays(6);
        var daysCompleted = dates.Count(date => date >= weekStart && date <= weekEnd);

        return new HabitDetails(habit, dates, weekStart, daysCompleted, dates.Contains(today));
    }

    public async Task<HabitCompletionResult> CompleteTodayAsync(int id, CancellationToken cancellationToken)
    {
        var habit = await context.Habits.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (habit is null)
        {
            return HabitCompletionResult.NotFound;
        }

        if (!habit.IsActive)
        {
            return HabitCompletionResult.Inactive;
        }

        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        if (await context.HabitEntries.AnyAsync(entry => entry.HabitId == id && entry.Date == today,
                cancellationToken))
        {
            return HabitCompletionResult.AlreadyRecorded;
        }

        var completion = new HabitEntry { HabitId = id, Date = today };
        context.HabitEntries.Add(completion);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return HabitCompletionResult.Recorded;
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // The unique index also protects requests that reach SaveChanges at the same time.
            context.Entry(completion).State = EntityState.Detached;
            return HabitCompletionResult.AlreadyRecorded;
        }
    }
}
