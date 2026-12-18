using EvoLift.Application.Enums;

namespace EvoLift.Application.DTO;

public class WorkoutDto
{
    public int Id { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public int DurationInSeconds { get; set; }
    public string? Notes { get; set; }
    public string? Name { get; set; }
    public List<MuscleGroups>? MuscleGroups { get; set; }
    public List<WorkoutExerciseCardioExecutionDto> Executions { get; set; } = [];
}
