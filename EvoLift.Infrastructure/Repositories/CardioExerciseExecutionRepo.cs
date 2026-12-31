using EvoLift.Application.RepositoryInterfaces;
using EvoLift.Domain.Entities;
using EvoLift.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EvoLift.Infrastructure.Repositories;

public class CardioExerciseExecutionRepo : Repository<CardioExerciseExecution>, ICardioExerciseExecutionRepo
{
	public CardioExerciseExecutionRepo(EvoLiftDbContext context) : base(context)
    {
    }

    public async Task<CardioExerciseExecution?> GetCardioExerciseExecutionWithAchievements(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await Entities
            .Include(c => c.CardioExerciseAchievements)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<CardioExerciseExecution>> GetCardioExerciseExecutionsWithAchievements(
        Expression<Func<CardioExerciseExecution, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return await Entities
            .Include(s => s.CardioExerciseAchievements)
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }
}
