namespace EvoLift.Domain.Entities;

public class WorkoutTemplateCardioExercise
{
    public int WorkoutTemplateId { get; set; }
    public required WorkoutTemplate WorkoutTemplate { get; set; }

    public int CardioExerciseId { get; set; }
    public required CardioExercise CardioExercise { get; set; }

    public int SequenceNumber { get; set; }
}
