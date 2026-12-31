using EvoLift.Application.Enums;

namespace EvoLift.Application.DTO;

public class WorkoutExerciseCardioExecutionDto
{
    public int ExecutionId { get; set; }
    public ExecutionType ExecutionType { get; set; }
    public int WorkoutSequenceNumber { get; set; }
    public required string ExerciseName { get; set; }
    public string? Image { get; set; }
    public bool IsPredefined { get; set; }
    public MuscleGroups TargetMuscleGroup { get; set; }
    public MainMuscleGroups TargetMainMuscleGroup { get; set; }
    public DisplayColors DisplayColor { get; set; }

    // Cardio-specific properties
    public double Distance { get; set; }
    public int DurationInSeconds { get; set; }
    public TimeSpan? AveragePace { get; set; }
    public int? Incline { get; set; }
    public int? AverageHeartRate { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public bool HasCardioAchievement { get; set; }

    // Exercise-specific properties
    public DateTime AddedAt { get; set; }
    public double OverallWeightInTons { get; set; }
    public ICollection<SetDto>? Sets { get; set; }
}
