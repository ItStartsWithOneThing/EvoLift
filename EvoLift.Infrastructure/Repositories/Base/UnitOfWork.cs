using EvoLift.Application.RepositoryInterfaces;
using EvoLift.Application.RepositoryInterfaces.Base;
using EvoLift.Infrastructure.Repositories;

namespace EvoLift.Infrastructure.Repositories.Base;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly EvoLiftDbContext _context;

    public IWorkoutRepo WorkoutRepo { get; }

    public UnitOfWork(EvoLiftDbContext context)
    {
        _context = context;
        WorkoutRepo = new WorkoutRepo(_context);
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
