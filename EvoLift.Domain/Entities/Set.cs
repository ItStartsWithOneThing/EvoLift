namespace EvoLift.Domain.Entities;

public class Set
{
    public int Id { get; set; }
    public int ExerciseExecutionSequenceNumber { get; set; }
    public int Repetitions { get; set; }
    public double WeightKg { get; set; }
    public bool IsWarmup { get; set; }
    public DateTime AddedAt { get; set; }

    public int ExerciseExecutionId { get; set; }
    public required ExerciseExecution ExerciseExecution { get; set; }

    public ExerciseAchievement? ExerciseAchievement { get; set; }
}
