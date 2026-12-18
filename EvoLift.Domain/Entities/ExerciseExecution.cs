namespace EvoLift.Domain.Entities;

public class ExerciseExecution
{
    public int Id { get; set; }
    public int WorkoutSequenceNumber { get; set; }
    public DateTime AddedAt { get; set; }
    public double OverallWeightInTons { get; set; }

    public ICollection<Set> Sets { get; set; } = [];

    public int ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;

    public int WorkoutId { get; set; }
    public Workout Workout { get; set; } = null!;
}
