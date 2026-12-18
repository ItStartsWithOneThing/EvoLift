using EvoLift.Application.RepositoryInterfaces;
using EvoLift.Domain.Entities;
using EvoLift.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace EvoLift.Infrastructure.Repositories;

public class ExerciseExecutionRepo : Repository<ExerciseExecution>, IExerciseExecutionRepo
{
    public ExerciseExecutionRepo(EvoLiftDbContext context) : base(context)
    {
    }

    public async Task<ExerciseExecution?> GetExerciseExecutionWithSets(int id, CancellationToken cancellationToken = default)
    {
        return await Entities
            .Include(ee => ee.Sets)
            .FirstOrDefaultAsync(ee => ee.Id == id, cancellationToken);
    }
}
