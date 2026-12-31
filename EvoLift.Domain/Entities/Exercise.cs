namespace EvoLift.Domain.Entities
{
    public class Exercise
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Image { get; set; }
        public bool IsPredefined { get; set; }

        public ICollection<ExerciseMuscleGroup> ExerciseMuscleGroups { get; set; } = [];

        public ICollection<WorkoutTemplateExercise> WorkoutTemplateExercises { get; set; } = [];

        public ICollection<ExerciseExecution> ExerciseExecutions { get; set; } = [];
    }
}
