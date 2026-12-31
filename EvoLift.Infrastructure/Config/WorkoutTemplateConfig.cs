using EvoLift.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvoLift.Infrastructure.Config;

public class WorkoutTemplateConfig : IEntityTypeConfiguration<WorkoutTemplate>
{
    public void Configure(EntityTypeBuilder<WorkoutTemplate> builder)
    {
        builder.HasKey(w => w.Id);

        builder.HasOne(w => w.Program);

        builder.HasMany(w => w.WorkoutTemplateExercises)
            .WithOne(wte => wte.WorkoutTemplate)
            .HasForeignKey(wte => wte.WorkoutTemplateId);

        builder.HasMany(w => w.WorkoutTemplateCardioExercises)
            .WithOne(wtce => wtce.WorkoutTemplate)
            .HasForeignKey(wtce => wtce.WorkoutTemplateId);
    }
}
