using EvoLift.Application.Enums;

namespace EvoLift.Application.DTO;

public class WorkoutInfoDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateTime StartDate { get; set; }
    public required string Duration { get; set; }
    public List<MainMuscleGroups>? MainMuscleGroups { get; set; }
    public string? Notes { get; set; }
    public string[]? Exercises { get; set; }
    public bool HasAchievement { get; set; }
}
