using EvoLift.Domain.Enums;

namespace EvoLift.Domain.Entities;

public class MuscleGroup
{
    public Guid Id { get; set; }
    public required MuscleGroups MuscleGroupName { get; set; }
    public CalendarDisplayColors CalendarDisplayColor { get; set; }
    public CalendarDisplayShapes CalendarDisplayShape { get; set; }
    public ICollection<ExerciseMuscleGroup> ExerciseMuscleGroups { get; set; } = [];
}
