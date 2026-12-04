namespace EvoLift.Domain.Entities;

public class WorkoutTemplateExercise
{
    public int WorkoutTemplateId { get; set; }
    public required WorkoutTemplate WorkoutTemplate { get; set; }

    public int ExerciseId { get; set; }
    public required Exercise Exercise { get; set; }

    public int SequenceNumber { get; set; }
}
