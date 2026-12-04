namespace EvoLift.Domain.Entities;

public class ExerciseExecution
{
    public int Id { get; set; }
    public int WorkoutSequenceNumber { get; set; }
    public DateTime AddedAt { get; set; }
    public double OverallWeightInTons { get; set; }

    public ICollection<Set>? Sets { get; set; }

    public int ExerciseId { get; set; }
    public required Exercise Exercise { get; set; }

    public int WorkoutId { get; set; }
    public required Workout Workout { get; set; }
}
