using EvoLift.Application.RepositoryInterfaces.Base;
using EvoLift.Domain.Entities;
using System.Linq.Expressions;

namespace EvoLift.Application.RepositoryInterfaces;

public interface ISetRepo : IRepository<Set>
{
    Task<IReadOnlyCollection<Set>> GetSetsWithAchievements(
        Expression<Func<Set, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<Set?> GetSetWithAchievement(
        int id,
        CancellationToken cancellationToken = default);
}
