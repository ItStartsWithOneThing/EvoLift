using EvoLift.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvoLift.Infrastructure.Config;

public class ExerciseMuscleGroupConfig : IEntityTypeConfiguration<ExerciseMuscleGroup>
{
    public void Configure(EntityTypeBuilder<ExerciseMuscleGroup> builder)
    {
        builder.HasKey(emg => new { emg.ExerciseId, emg.MuscleGroupId });

        builder.HasOne(emg => emg.Exercise)
            .WithMany(e => e.ExerciseMuscleGroups)
            .HasForeignKey(emg => emg.ExerciseId);

        builder.HasOne(emg => emg.MuscleGroup)
            .WithMany(m => m.ExerciseMuscleGroups)
            .HasForeignKey(emg => emg.MuscleGroupId);
    }
}
