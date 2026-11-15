namespace EvoLift.Domain.Entities;

public class WorkoutTemplateCardioExercise
{
    public Guid WorkoutTemplateId { get; set; }
    public required WorkoutTemplate WorkoutTemplate { get; set; }

    public Guid CardioExerciseId { get; set; }
    public required CardioExercise CardioExercise { get; set; }

    public int SequenceNumber { get; set; }
}
