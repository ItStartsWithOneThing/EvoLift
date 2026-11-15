using EvoLift.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvoLift.Infrastructure.Config;

public class ExerciseExecutionConfig : IEntityTypeConfiguration<ExerciseExecution>
{
    public void Configure(EntityTypeBuilder<ExerciseExecution> builder)
    {
        builder.HasKey(e => e.Id);

        builder.HasMany(e => e.Sets);

        builder.HasOne(e => e.Workout)
            .WithMany(w => w.ExerciseExecutions);
        builder.HasOne(c => c.Exercise);
    }
}