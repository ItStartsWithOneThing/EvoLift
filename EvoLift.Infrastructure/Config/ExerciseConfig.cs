using EvoLift.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvoLift.Infrastructure.Config;

public class ExerciseConfig : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> builder)
    {
        builder.HasKey(e => e.Id);

        builder.HasMany(e => e.WorkoutTemplateExercises)
            .WithOne(wte => wte.Exercise)
            .HasForeignKey(wte => wte.ExerciseId);
    }
}
