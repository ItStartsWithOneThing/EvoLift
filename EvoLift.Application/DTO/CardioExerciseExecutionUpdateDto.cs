namespace EvoLift.Application.DTO;

public class CardioExerciseExecutionUpdateDto
{
    public int Id { get; set; }
    public int? DistanceInMeters { get; set; }
    public int? AveragePace { get; set; }
    public int? Incline { get; set; }
    public int? AverageHeartRate { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
}
