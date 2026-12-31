using EvoLift.Application.RepositoryInterfaces;
using EvoLift.Domain.Entities;
using EvoLift.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EvoLift.Infrastructure.Repositories;

public class SetRepo : Repository<Set>, ISetRepo
{
	public SetRepo(EvoLiftDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyCollection<Set>> GetSetsWithAchievements(
        Expression<Func<Set, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return await Entities
            .Include(s => s.ExerciseAchievement)
            .Include(s => s.ExerciseExecution)
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Set?> GetSetWithAchievement(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await Entities
            .Include(s => s.ExerciseAchievement)
            .Include(s => s.ExerciseExecution)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }
}
