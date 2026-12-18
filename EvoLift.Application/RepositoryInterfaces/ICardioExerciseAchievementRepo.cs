using System.Linq.Expressions;
using EvoLift.Application.RepositoryInterfaces.Base;
using EvoLift.Domain.Entities;

namespace EvoLift.Application.RepositoryInterfaces;

public interface ICardioExerciseAchievementRepo : IRepository<CardioExerciseAchievement>
{
    Task<IReadOnlyCollection<CardioExerciseAchievement>?> GetCardioExerciseAchievements(
        Expression<Func<CardioExerciseAchievement, bool>> predicate,
        CancellationToken cancellationToken = default);
}
