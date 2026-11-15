namespace EvoLift.Domain.Entities;

public class ExerciseMuscleGroup
{
    public Guid ExerciseId { get; set; }
    public required Exercise Exercise { get; set; }

    public Guid MuscleGroupId { get; set; }
    public required MuscleGroup MuscleGroup { get; set; }

    public bool IsTargetMuscleGroupForExercise { get; set; }
}
