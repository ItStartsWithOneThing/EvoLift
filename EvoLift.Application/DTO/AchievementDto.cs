using EvoLift.Application.Enums;

namespace EvoLift.Application.DTO;

public class AchievementDto
{
    public int Id { get; set; }
    public int WorkoutId { get; set; }
    public ExecutionType ExecutionType { get; set; }
    public bool IsMainAchievement { get; set; }
    public required string ExerciseName { get; set; } // Group cardio achievements based on this prop
    public required string Result { get; set; }
}
