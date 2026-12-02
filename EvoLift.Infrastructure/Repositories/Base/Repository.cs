using EvoLift.Application.RepositoryInterfaces.Base;

namespace EvoLift.Infrastructure.Repositories.Base;

public class Repository<TEntity>(EvoLiftDbContext context)
    : ReadOnlyRepository<TEntity>(context), IRepository<TEntity> where TEntity : class
{
    public void Add(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        Entities.Add(entity);
    }

    public void Update(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        Entities.Update(entity);
    }

    public void Remove(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        Entities.Remove(entity);
    }
}
