using EvoLift.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvoLift.Infrastructure.Config;

public class WorkoutConfig : IEntityTypeConfiguration<Workout>
{
    public void Configure(EntityTypeBuilder<Workout> builder)
    {
        builder.HasKey(w => w.Id);

        builder.HasMany(w => w.CardioExecutions)
            .WithOne(c => c.Workout)
            .HasForeignKey(c => c.WorkoutId);

        builder.HasMany(w => w.ExerciseExecutions)
            .WithOne(e => e.Workout)
            .HasForeignKey(e => e.WorkoutId);
    }
}
