using EvoLift.Application.RepositoryInterfaces;
using EvoLift.Application.RepositoryInterfaces.Base;

namespace EvoLift.Infrastructure.Repositories.Base;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly EvoLiftDbContext _context;

    public IWorkoutRepo WorkoutRepo { get; }
    public IExerciseRepo ExerciseRepo { get; }
    public ISetRepo SetRepo { get; }
    public ICardioExerciseRepo CardioExerciseRepo { get; }
    public IUserSettingsRepo UserSettingsRepo { get; }
    public IExerciseAchievementRepo ExerciseAchievementRepo { get; }
    public IExerciseExecutionRepo ExerciseExecutionRepo { get; }
    public ICardioExerciseExecutionRepo CardioExerciseExecutionRepo { get; }
    public ICardioExerciseAchievementRepo CardioExerciseAchievementRepo { get; }

    public UnitOfWork(EvoLiftDbContext context)
    {
        _context = context;
        WorkoutRepo = new WorkoutRepo(_context);
        ExerciseRepo = new ExerciseRepo(_context);
        SetRepo = new SetRepo(_context);
        CardioExerciseRepo = new CardioExerciseRepo(_context);
        UserSettingsRepo = new UserSettingsRepo(_context);
        UserSettingsRepo = new UserSettingsRepo(_context);
        ExerciseAchievementRepo = new ExerciseAchievementRepo(_context);
        ExerciseExecutionRepo = new ExerciseExecutionRepo(_context);
        CardioExerciseExecutionRepo = new CardioExerciseExecutionRepo(_context);
        CardioExerciseAchievementRepo = new CardioExerciseAchievementRepo(_context);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        return _context.DisposeAsync();
    }
}
