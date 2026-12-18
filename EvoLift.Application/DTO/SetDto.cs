namespace EvoLift.Application.DTO;

public class SetDto
{
    public int Id { get; set; }
    public int ExerciseExecutionSequenceNumber { get; set; }
    public int Repetitions { get; set; }
    public double Weight { get; set; }
    public bool IsWarmup { get; set; }
    public DateTime AddedAt { get; set; }
    public bool HasAchievement { get; set; }
}
