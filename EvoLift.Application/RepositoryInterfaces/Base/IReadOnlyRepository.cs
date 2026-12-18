using System.Linq.Expressions;

namespace EvoLift.Application.RepositoryInterfaces.Base;

/// <summary>
/// Provides materialized read operations for an entity type.
/// </summary>
/// <remarks>
/// Serves as a base interface for <see cref="IRepository{TEntity}"/>.
/// </remarks>
public interface IReadOnlyRepository<TEntity> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(
        CancellationToken cancellationToken = default);
}
