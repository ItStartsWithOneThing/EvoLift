using EvoLift.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvoLift.Infrastructure.Config;

public class ExerciseAchievementConfig : IEntityTypeConfiguration<ExerciseAchievement>
{
    public void Configure(EntityTypeBuilder<ExerciseAchievement> builder)
    {
        builder.HasKey(a => a.Id);

        builder.HasOne(a => a.Set)
            .WithOne(s => s.ExerciseAchievement)
            .HasForeignKey<ExerciseAchievement>(a => a.SetId);
    }
}
