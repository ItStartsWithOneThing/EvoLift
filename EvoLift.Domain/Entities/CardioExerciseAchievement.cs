using EvoLift.Domain.Enums;

namespace EvoLift.Domain.Entities;

public class CardioExerciseAchievement
{
    public int Id { get; set; }
    public int CardioExerciseId { get; set; }
    public bool IsMainAchievement { get; set; }
    public CardioAchievementTypes AchievementType { get; set; }
    public DateTime DateAchieved { get; set; }

    public int CardioExerciseExecutionId { get; set; }
    public CardioExerciseExecution? CardioExerciseExecution { get; set; }
}
