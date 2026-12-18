using EvoLift.Domain.Enums;

namespace EvoLift.Domain.Entities;

public class MuscleGroup
{
    public int Id { get; set; }
    public required MuscleGroups MuscleGroupName { get; set; }
    public required MainMuscleGroups MainMuscleGroupName { get; set; }
    public required DisplayColors DisplayColor { get; set; }
    public required CalendarDisplayShapes CalendarDisplayShape { get; set; }

    public ICollection<ExerciseMuscleGroup> ExerciseMuscleGroups { get; set; } = [];
}
