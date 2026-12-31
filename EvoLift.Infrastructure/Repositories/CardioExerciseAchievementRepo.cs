using System.Linq.Expressions;
using EvoLift.Application.RepositoryInterfaces;
using EvoLift.Domain.Entities;
using EvoLift.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace EvoLift.Infrastructure.Repositories;

public class CardioExerciseAchievementRepo : Repository<CardioExerciseAchievement>, ICardioExerciseAchievementRepo
{
    public CardioExerciseAchievementRepo(EvoLiftDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyCollection<CardioExerciseAchievement>?> GetCardioExerciseAchievements(
        CancellationToken cancellationToken = default)
    {
        return await Entities
            .Include(x => x.CardioExerciseExecution)
                .ThenInclude(x => x.CardioExercise)
            .Include(x => x.CardioExerciseExecution)
                .ThenInclude(x => x.Workout)
            .ToListAsync(cancellationToken);
    }

    public async Task<CardioExerciseAchievement?> GetCardioExerciseAchievement(
        Expression<Func<CardioExerciseAchievement, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return await Entities
            .Include(x => x.CardioExerciseExecution)
                .ThenInclude(x => x.CardioExercise)
            .Include(x => x.CardioExerciseExecution)
                .ThenInclude(x => x.Workout)
            .FirstOrDefaultAsync(predicate, cancellationToken);
    }
}
