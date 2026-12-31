using EvoLift.Domain.Enums;

namespace EvoLift.Domain.Entities;

public class CardioExercise
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Image { get; set; }
    public bool IsPredefined { get; set; }
    public DisplayColors DisplayColor { get; set; }

    public ICollection<WorkoutTemplateCardioExercise> WorkoutTemplateCardioExercises { get; set; } = [];
    public ICollection<CardioExerciseExecution> CardioExerciseExecutions { get; set; } = [];
}
