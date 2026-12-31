using EvoLift.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvoLift.Infrastructure.Config;

public class CardioExerciseAchievementConfig : IEntityTypeConfiguration<CardioExerciseAchievement>
{
    public void Configure(EntityTypeBuilder<CardioExerciseAchievement> builder)
    {
        builder.HasKey(ca => ca.Id);

        builder.HasOne(ca => ca.CardioExerciseExecution)
            .WithMany(ce => ce.CardioExerciseAchievements)
            .HasForeignKey(ca => ca.CardioExerciseExecutionId);
    }
}
