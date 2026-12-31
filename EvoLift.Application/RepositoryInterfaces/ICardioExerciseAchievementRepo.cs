using EvoLift.Application.RepositoryInterfaces.Base;
using EvoLift.Domain.Entities;
using System.Linq.Expressions;

namespace EvoLift.Application.RepositoryInterfaces;

public interface ICardioExerciseAchievementRepo : IRepository<CardioExerciseAchievement>
{
    Task<IReadOnlyCollection<CardioExerciseAchievement>?> GetCardioExerciseAchievements(
        CancellationToken cancellationToken = default);
    Task<CardioExerciseAchievement?> GetCardioExerciseAchievement(
        Expression<Func<CardioExerciseAchievement, bool>> predicate,
        CancellationToken cancellationToken = default);
}
