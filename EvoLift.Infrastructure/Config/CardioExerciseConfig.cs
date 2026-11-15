using EvoLift.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvoLift.Infrastructure.Config;

public class CardioExerciseConfig : IEntityTypeConfiguration<CardioExercise>
{
    public void Configure(EntityTypeBuilder<CardioExercise> builder)
    {
        builder.HasKey(c => c.Id);

        builder.HasMany(c => c.WorkoutTemplateCardioExercises)
            .WithOne(wtce => wtce.CardioExercise)
            .HasForeignKey(wtce => wtce.CardioExerciseId);
    }
}
