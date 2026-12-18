namespace EvoLift.Domain.Entities;

public class ExerciseAchievement
{
    public int Id { get; set; }
    public bool IsCurrentForExercise { get; set; }
    public bool IsMainAchievement { get; set; }
    public DateTime DateAchieved { get; set; }

    public int SetId { get; set; }
    public required Set Set { get; set; }
}
