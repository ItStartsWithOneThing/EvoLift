namespace EvoLift.Domain.Entities;

public class WorkoutTemplate
{
    public Guid Id { get; set; }
    public string? Description { get; set; }
    public int ProgramSequenceNumber { get; set; }

    public ICollection<WorkoutTemplateExercise> WorkoutTemplateExercises { get; set; } = [];
    public ICollection<WorkoutTemplateCardioExercise> WorkoutTemplateCardioExercises { get; set; } = [];

    public Guid ProgramId { get; set; }
    public required Program Program { get; set; }
}
