namespace EvoLift.Domain.Entities;

public class ExerciseAchievement
{
    public int Id { get; set; }
    public int ExerciseId { get; set; }
    public bool IsMainAchievement { get; set; }
    public DateTime DateAchieved { get; set; }

    public int SetId { get; set; }
    public Set? Set { get; set; }
}
