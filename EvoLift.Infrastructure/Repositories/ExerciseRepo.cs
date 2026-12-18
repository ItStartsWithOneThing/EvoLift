using EvoLift.Application.RepositoryInterfaces;
using EvoLift.Domain.Entities;
using EvoLift.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace EvoLift.Infrastructure.Repositories;

public class ExerciseRepo : Repository<Exercise>, IExerciseRepo
{
    public ExerciseRepo(EvoLiftDbContext context) : base(context)
    {
    }

    public async Task<Exercise?> GetExerciseWithMusleGroups(int id, CancellationToken cancellationToken = default)
    {
        return await Entities
            .Include(e => e.ExerciseMuscleGroups)
            .FirstOrDefaultAsync(ee => ee.Id == id, cancellationToken);
    }
}
