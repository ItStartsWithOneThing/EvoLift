using System.Linq.Expressions;
using EvoLift.Application.RepositoryInterfaces.Base;
using EvoLift.Domain.Entities;

namespace EvoLift.Application.RepositoryInterfaces;

public interface IExerciseAchievementRepo : IRepository<ExerciseAchievement>
{
    Task<IReadOnlyCollection<ExerciseAchievement>?> GetExerciseAchievements(
        CancellationToken cancellationToken = default);

    Task<ExerciseAchievement?> GetExerciseAchievement(
        Expression<Func<ExerciseAchievement, bool>> predicate,
        CancellationToken cancellationToken = default);
}
