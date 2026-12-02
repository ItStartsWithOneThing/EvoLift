namespace EvoLift.Application.RepositoryInterfaces.Base;

/// <summary>
/// Provides read operations and stages entity changes for persistence.
/// </summary>
/// <remarks>
/// Mutations do not save changes. Use <see cref="IUnitOfWork.SaveChangesAsync"/>
/// on the unit of work shared by the repositories to persist staged changes.
/// </remarks>
public interface IRepository<TEntity> : IReadOnlyRepository<TEntity> where TEntity : class
{
    void Add(TEntity entity);

    void Update(TEntity entity);

    void Remove(TEntity entity);
}
