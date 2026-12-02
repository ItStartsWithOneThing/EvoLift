using EvoLift.Application.RepositoryInterfaces.Base;
using Microsoft.EntityFrameworkCore;

namespace EvoLift.Infrastructure.Repositories.Base;

public sealed class UnitOfWorkFactory : IUnitOfWorkFactory
{
    private readonly IDbContextFactory<EvoLiftDbContext> _contextFactory;

    public UnitOfWorkFactory(
        IDbContextFactory<EvoLiftDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IUnitOfWork> CreateAsync()
    {
        var context = await _contextFactory.CreateDbContextAsync();

        return new UnitOfWork(context);
    }
}
