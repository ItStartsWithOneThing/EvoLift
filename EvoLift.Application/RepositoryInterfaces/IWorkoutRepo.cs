using EvoLift.Application.RepositoryInterfaces.Base;
using EvoLift.Domain.Entities;
using System.Linq.Expressions;

namespace EvoLift.Application.RepositoryInterfaces;

public interface IWorkoutRepo : IRepository<Workout>
{
    Task<Workout?> GetWorkoutById(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Workout>> GetWorkoutsWithExecutions(
        Expression<Func<Workout, bool>> predicate,
        CancellationToken cancellationToken = default);
}
