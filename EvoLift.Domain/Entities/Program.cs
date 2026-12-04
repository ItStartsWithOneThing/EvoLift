namespace EvoLift.Domain.Entities;

public class Program
{
    public int Id { get; set; }
    public string? Description { get; set; }
    public bool IsCurrent { get; set; }
    public DateTime CreatedAt { get; set; }

    public required ICollection<WorkoutTemplate> WorkoutTemplates { get; set; }
}
