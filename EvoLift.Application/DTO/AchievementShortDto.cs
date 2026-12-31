using EvoLift.Application.Enums;

namespace EvoLift.Application.DTO;

public class AchievementShortDto
{
    public int TargetId { get; set; } // Set Id or CardioExerciseExecution Id
    public int AchievementId { get; set; }
    public ExecutionType ExecutionType { get; set; }
}
