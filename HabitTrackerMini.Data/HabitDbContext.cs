using HabitTrackerMini.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace HabitTrackerMini.Data
{
    public class HabitDbContext : DbContext
    {
        public HabitDbContext(DbContextOptions<HabitDbContext> options)
            : base(options)
        {
        }

        public DbSet<Habit> Habits => Set<Habit>();

        public DbSet<HabitCategory> HabitCategories => Set<HabitCategory>();

        public DbSet<HabitEntry> HabitEntries => Set<HabitEntry>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var category = modelBuilder.Entity<HabitCategory>();
            category.HasKey(item => item.Id);
            category.Property(item => item.Name)
                .IsRequired()
                .HasMaxLength(HabitCategory.NameMaxLength)
                .UseCollation("Latin1_General_100_BIN2");
            category.HasIndex(item => item.Name).IsUnique();

            var habit = modelBuilder.Entity<Habit>();
            habit.HasKey(item => item.Id);
            habit.Property(item => item.Name).IsRequired().HasMaxLength(Habit.NameMaxLength);
            habit.Property(item => item.Description).IsRequired().HasMaxLength(Habit.DescriptionMaxLength);
            habit.ToTable("Habits", table => table.HasCheckConstraint("CK_Habits_WeeklyGoal",
                $"[WeeklyGoal] BETWEEN {Habit.MinWeeklyGoal} AND {Habit.MaxWeeklyGoal}"));
            habit.HasOne(item => item.Category)
                .WithMany(item => item.Habits)
                .HasForeignKey(item => item.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            var entry = modelBuilder.Entity<HabitEntry>();
            entry.HasKey(item => item.Id);
            entry.Property(item => item.Date).HasColumnType("date");
            entry.HasIndex(item => new { item.HabitId, item.Date }).IsUnique();
            entry.HasOne(item => item.Habit)
                .WithMany(item => item.Entries)
                .HasForeignKey(item => item.HabitId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
