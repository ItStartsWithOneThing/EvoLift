namespace EvoLift.Application.RepositoryInterfaces.Base;

/// <summary>
/// Persists staged changes from repositories sharing the same persistence context.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    IWorkoutRepo WorkoutRepo { get; }

    /// <summary>
    /// Saves pending changes and returns the number of state entries written.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
