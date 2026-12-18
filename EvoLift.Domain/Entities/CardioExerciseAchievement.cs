namespace EvoLift.Domain.Entities;

public class CardioExerciseAchievement
{
    public int Id { get; set; }
    public bool IsCurrentForExercise { get; set; }
    public bool IsMainAchievement { get; set; }
    public bool IsBestTempo { get; set; }
    public bool IsLongestSession { get; set; }
    public bool IsLongestDistance { get; set; }
    public DateTime DateAchieved { get; set; }

    public int CardioExerciseExecutionId { get; set; }
    public required CardioExerciseExecution CardioExerciseExecution { get; set; }
}
