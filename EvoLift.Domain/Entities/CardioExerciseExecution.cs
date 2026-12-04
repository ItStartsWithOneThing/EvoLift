namespace EvoLift.Domain.Entities;

public class CardioExerciseExecution
{
    public int Id { get; set; }
    public int WorkoutSequenceNumber { get; set; }
    public int DistanceInMeters { get; set; }
    public int DurationInSeconds { get; set; }
    public int? AveragePace { get; set; }
    public int? Incline { get; set; }
    public int? AverageHeartRate { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime EndedAt { get; set; }

    public int CardioExerciseId { get; set; }
    public required CardioExercise CardioExercise { get; set; }

    public int WorkoutId { get; set; }
    public required Workout Workout { get; set; }
}
