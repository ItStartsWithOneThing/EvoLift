using EvoLift.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvoLift.Infrastructure.Config;

public class CardioExerciseExecutionConfig : IEntityTypeConfiguration<CardioExerciseExecution>
{
    public void Configure(EntityTypeBuilder<CardioExerciseExecution> builder)
    {
        builder.HasKey(c => c.Id);

        builder.HasOne(c => c.Workout)
            .WithMany(w => w.CardioExecutions)
            .HasForeignKey(c => c.WorkoutId);

        builder.HasOne(c => c.CardioExercise)
            .WithMany(ce => ce.CardioExerciseExecutions)
            .HasForeignKey(ce => ce.CardioExerciseId);
    }
}