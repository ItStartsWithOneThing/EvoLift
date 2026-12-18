using EvoLift.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvoLift.Infrastructure.Config;

public class ProgramConfig : IEntityTypeConfiguration<Program>
{
    public void Configure(EntityTypeBuilder<Program> builder)
    {
        builder.HasKey(p => p.Id);

        builder.HasMany(p => p.WorkoutTemplates)
            .WithOne(w => w.Program)
            .OnDelete(DeleteBehavior.NoAction); //TODO: Consider setup the behavior for deleting
    }
}
