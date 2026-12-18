using System.Linq.Expressions;
using EvoLift.Application.RepositoryInterfaces.Base;
using Microsoft.EntityFrameworkCore;

namespace EvoLift.Infrastructure.Repositories.Base;

public class ReadOnlyRepository<TEntity>(EvoLiftDbContext context)
    : IReadOnlyRepository<TEntity> where TEntity : class
{
    protected DbSet<TEntity> Entities { get; } = context.Set<TEntity>();

    public async Task<TEntity?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await Entities.FindAsync(id, cancellationToken);
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await Entities.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return await Entities.Where(predicate).ToListAsync(cancellationToken);
    }

    public Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return Entities.AnyAsync(predicate, cancellationToken);
    }

    public Task<bool> AnyAsync(
        CancellationToken cancellationToken = default)
    {
        return Entities.AnyAsync(cancellationToken);
    }
}
