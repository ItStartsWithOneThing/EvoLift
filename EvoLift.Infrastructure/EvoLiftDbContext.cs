using EvoLift.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EvoLift.Infrastructure;

public sealed class EvoLiftDbContext(
    DbContextOptions<EvoLiftDbContext> options) : DbContext(options)
{
    public DbSet<WorkoutTemplate> WorkoutTemplates { get; set; }
    public DbSet<WorkoutTemplateCardioExercise> WorkoutTemplateCardioExercises { get; set; }
    public DbSet<WorkoutTemplateExercise> WorkoutTemplateExercises { get; set; }
    public DbSet<Workout> Workouts { get; set; }
    public DbSet<UserSettings> UserSettings { get; set; }
    public DbSet<Set> Sets { get; set; }
    public DbSet<Program> Programs { get; set; }
    public DbSet<MuscleGroup> MuscleGroups { get; set; }
    public DbSet<ExerciseExecution> ExerciseExecutions { get; set; }
    public DbSet<Exercise> Exercises { get; set; }
    public DbSet<ExerciseMuscleGroup> ExerciseMuscleGroups { get; set; }
    public DbSet<CardioExerciseExecution> CardioExerciseExecutions { get; set; }
    public DbSet<CardioExercise> CardioExercises { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EvoLiftDbContext).Assembly);
    }
}
