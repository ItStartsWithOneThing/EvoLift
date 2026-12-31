using EvoLift.Application.RepositoryInterfaces;
using EvoLift.Domain.Entities;
using EvoLift.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EvoLift.Infrastructure.Repositories;

public class WorkoutRepo : Repository<Workout>, IWorkoutRepo
{
    public WorkoutRepo(EvoLiftDbContext context) : base(context)
    {
    }

    public async Task<Workout?> GetWorkoutById(int id, CancellationToken cancellationToken = default)
    {
        return await Entities
            .Include(w => w.CardioExecutions)
                .ThenInclude(c => c.CardioExercise)
            .Include(w => w.CardioExecutions)
                .ThenInclude(c => c.CardioExerciseAchievements)
            .Include(w => w.ExerciseExecutions)
                .ThenInclude(ee => ee.Exercise)
                    .ThenInclude(ex => ex.ExerciseMuscleGroups)
                        .ThenInclude(emg => emg.MuscleGroup)
            .Include(w => w.ExerciseExecutions)
                .ThenInclude(e => e.Sets)
            .Where(w => w.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Workout>> GetWorkoutsWithExecutions(
        Expression<Func<Workout, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return await Entities
            .Include(w => w.CardioExecutions)
                .ThenInclude(c => c.CardioExercise)
            .Include(w => w.CardioExecutions)
                .ThenInclude(c => c.CardioExerciseAchievements) //TODO: consider removing this include if not needed in the future
            .Include(w => w.ExerciseExecutions)
                .ThenInclude(ee => ee.Exercise)
                    .ThenInclude(ex => ex.ExerciseMuscleGroups)
                        .ThenInclude(emg => emg.MuscleGroup)
            .Include(w => w.ExerciseExecutions)
                .ThenInclude(e => e.Sets)
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }
}
