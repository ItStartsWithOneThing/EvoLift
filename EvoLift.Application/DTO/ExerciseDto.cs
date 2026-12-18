namespace EvoLift.Application.DTO;

public class ExerciseDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Image { get; set; }
    public bool IsPredefined { get; set; }
}
