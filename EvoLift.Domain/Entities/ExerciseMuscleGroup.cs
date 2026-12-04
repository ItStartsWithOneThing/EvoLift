namespace EvoLift.Domain.Entities;

public class ExerciseMuscleGroup
{
    public int ExerciseId { get; set; }
    public required Exercise Exercise { get; set; }

    public int MuscleGroupId { get; set; }
    public required MuscleGroup MuscleGroup { get; set; }

    public bool IsTargetMuscleGroupForExercise { get; set; }
}
