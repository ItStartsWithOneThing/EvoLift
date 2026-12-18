using System.Linq.Expressions;
using EvoLift.Application.RepositoryInterfaces;
using EvoLift.Domain.Entities;
using EvoLift.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace EvoLift.Infrastructure.Repositories;

public class ExerciseAchievementRepo : Repository<ExerciseAchievement>, IExerciseAchievementRepo
{
    public ExerciseAchievementRepo(EvoLiftDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyCollection<ExerciseAchievement>?> GetExerciseAchievements(
        Expression<Func<ExerciseAchievement, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return await Entities
            .Include(x => x.Set)
                .ThenInclude(x => x.ExerciseExecution)
                    .ThenInclude(x => x.Exercise)
            .Include(x => x.Set)
                .ThenInclude(x => x.ExerciseExecution)
                    .ThenInclude(x => x.Workout)
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }
}
