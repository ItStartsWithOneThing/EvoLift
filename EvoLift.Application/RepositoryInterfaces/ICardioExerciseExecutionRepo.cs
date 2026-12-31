using EvoLift.Application.RepositoryInterfaces.Base;
using EvoLift.Domain.Entities;
using System.Linq.Expressions;

namespace EvoLift.Application.RepositoryInterfaces;

public interface ICardioExerciseExecutionRepo : IRepository<CardioExerciseExecution>
{
    Task<CardioExerciseExecution?> GetCardioExerciseExecutionWithAchievements(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<CardioExerciseExecution>> GetCardioExerciseExecutionsWithAchievements(
        Expression<Func<CardioExerciseExecution, bool>> predicate,
        CancellationToken cancellationToken = default);
}
