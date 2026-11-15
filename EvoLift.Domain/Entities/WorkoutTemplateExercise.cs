namespace EvoLift.Domain.Entities;

public class WorkoutTemplateExercise
{
    public Guid WorkoutTemplateId { get; set; }
    public required WorkoutTemplate WorkoutTemplate { get; set; }

    public Guid ExerciseId { get; set; }
    public required Exercise Exercise { get; set; }

    public int SequenceNumber { get; set; }
}
